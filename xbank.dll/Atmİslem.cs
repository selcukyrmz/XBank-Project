// X Bank - Copyright (c) 2026 Selçuk Yörümez. All rights reserved.
// Yalnızca inceleme ve kişisel deneme amaçlıdır; yeniden yayınlanamaz. Bkz. LICENSE.

using MySql.Data.MySqlClient;
using System;
using System.Collections.Generic;
using System.Data;
using System.Diagnostics;
using System.Linq;
using System.Security.Cryptography;
using System.Text;
using System.Text.RegularExpressions;
using System.Threading.Tasks;

namespace xbank.dll
{
    public class Atmİslem
    {
        // Database bağlantısı
        private readonly DBbaglanti db = new DBbaglanti();
        private static readonly Random rnd = new Random();

        // En fazla işlem yapılabilecek tutar
        private const decimal EnFazlaTutar = 1000000000m;

        // Şifre yenilemeler arasında beklenmesi gereken süre (saat)
        private const int SifreYenilemeBeklemeSaat = 24;

        // Hata gösterimi
        public string SonHata { get; private set; } = "";

        // Havale alıcı ad-soyad
        public string SonAliciAdSoyad { get; private set; } = "";

        // Şifre hashleme -> SifreHashle(parameter) fonksionu
        private static string SifreHashle(string sifre)
        {
            byte[] tuz = new byte[16];
            using (RNGCryptoServiceProvider r = new RNGCryptoServiceProvider())
            {
                r.GetBytes(tuz);
            }

            byte[] hash = new Rfc2898DeriveBytes(sifre, tuz, 10000).GetBytes(32);
            return "10000:" + Convert.ToBase64String(tuz) + ":" + Convert.ToBase64String(hash);
        }

        // Şifre doğrulama -> SifreDogrula(parameters) fonksiyonu
        private static bool SifreDogrula(string sifre, string kayit)
        {
            try
            {
                string[] parca = kayit.Split(':');
                if (parca.Length != 3) return false;

                int tekrar = int.Parse(parca[0]);
                byte[] tuz = Convert.FromBase64String(parca[1]);
                byte[] beklenen = Convert.FromBase64String(parca[2]);
                byte[] hesaplanan = new Rfc2898DeriveBytes(sifre, tuz, tekrar).GetBytes(beklenen.Length);

                int fark = 0;
                for (int i = 0; i < beklenen.Length; i++)
                {
                    fark |= (hesaplanan[i] ^ beklenen[i]);
                }
                return fark == 0;
            }
            catch
            {
                return false;
            }
        }

        // Şifre kuralı: 8-64 karakter, en az 1 büyük harf, 1 küçük harf ve 1 rakam -> SifreKuraliGecerliMi(parameter) fonksiyonu
        private bool SifreKuraliGecerliMi(string sifre)
        {
            if (sifre == null || sifre.Length < 8 || sifre.Length > 64)
            {
                SonHata = "Şifre 8 ile 64 karakter arasında olmalıdır.";
                return false;
            }

            bool buyuk = false, kucuk = false, rakam = false;
            foreach (char c in sifre)
            {
                if (char.IsUpper(c)) buyuk = true;
                else if (char.IsLower(c)) kucuk = true;
                else if (c >= '0' && c <= '9') rakam = true;
            }

            if (!buyuk || !kucuk || !rakam)
            {
                SonHata = "Şifre en az 1 büyük harf, 1 küçük harf ve 1 rakam içermelidir.";
                return false;
            }
            return true;
        }

        // 'Türkiye Cumhuriyeti' Kimlik Numarasının geçerli olup olmadığını kontrol et -> TcGecerliMi(parameter) fonksiyonu
        // Deneme Amaçlı 'Türkiye Cumhuriyeti' Kimlik Numaraları; (tamamen uydurmadır, gerçek 'Türkiye Cumhuriyeti' Kimlik Numaralarını yansıtmamaktadır)

        // 1: 11111111110
        // 2: 22222222220
        // 3: 33333333333
        // 4: 44444444441
        // 5: 55555555552
        // 6: 66666666663
        // 7: 77777777774
        // 8: 88888888885
        // 9: 99999999996
        // 10: 10000000146

        public static bool TcGecerliMi(string tc)
        {
            if (tc == null || tc.Length != 11) return false;

            foreach (char c in tc)
            {
                if (c < '0' || c > '9') return false;
            }

            int[] d = new int[11];
            for (int i = 0; i < 11; i++) d[i] = tc[i] - '0';

            int tekler = d[0] + d[2] + d[4] + d[6] + d[8];
            int ciftler = d[1] + d[3] + d[5] + d[7];
            int onuncu = ((tekler * 7 - ciftler) % 10 + 10) % 10;

            int toplam = 0;
            for (int i = 0; i < 10; i++) toplam += d[i];

            return d[0] != 0 && d[9] == onuncu && d[10] == toplam % 10;
        }

        // Tutarın geçerli olup olmadığını kontrol et -> TutarGecerliMi(parameter) fonksiyonu
        private bool TutarGecerliMi(decimal tutar)
        {
            if (tutar <= 0)
            {
                SonHata = "Tutar sıfırdan büyük olmalıdır.";
                return false;
            }
            if (tutar > EnFazlaTutar)
            {
                SonHata = "Tek seferde bu kadar yüksek tutar girilemez.";
                return false;
            }
            if (Math.Round(tutar, 2) != tutar)
            {
                SonHata = "Tutar en fazla 2 ondalık basamaklı olabilir.";
                return false;
            }
            return true;
        }

        // Rakam üretme -> RakamUret(parameter) fonksiyonu
        private static string RakamUret(int uzunluk)
        {
            StringBuilder sb = new StringBuilder();
            for (int i = 0; i < uzunluk; i++) sb.Append(rnd.Next(0, 10));
            return sb.ToString();
        }

        // IBAN üretme -> Iban Uret(parameter) fonksiyonu
        private static string IbanUret()
        {
            string bban = "001000" + RakamUret(16);
            string sayisal = bban + "292700";

            int kalan = 0;
            foreach (char c in sayisal)
            {
                kalan = (kalan * 10 + (c - '0')) % 97;
            }

            int kontrol = 98 - kalan;
            return "TR" + kontrol.ToString("00") + bban;
        }

        // Hesabın olup olmadığnı kontrol et -> HesapVarMi(parameters / 2 SQL / 2 değişken) fonksiyonu
        private bool HesapVarMi(MySqlConnection conn, MySqlTransaction tr, string hesapNo, string iban)
        {
            using (MySqlCommand cmd = new MySqlCommand("SELECT COUNT(*) FROM Hesaplar WHERE _hesapNo = @no OR _IBAN = @iban", conn, tr))
            {
                cmd.Parameters.AddWithValue("@no", hesapNo);
                cmd.Parameters.AddWithValue("@iban", iban);
                return Convert.ToInt32(cmd.ExecuteScalar()) > 0;
            }
        }

        // Giriş Yapma -> GirisYap(parameters) fonksiyonu
        public bool GirisYap(string tc, string sifre)
        {
            SonHata = "";
            if (string.IsNullOrEmpty(tc) || string.IsNullOrEmpty(sifre)) return false;

            try
            {
                using (MySqlConnection conn = db.baglanti())
                {
                    using (MySqlCommand cmd = new MySqlCommand(
                        "SELECT m._musteriID, m._adsoyad, m._Sifre, h._hesapID, h._hesapNo, h._IBAN, h._bakiye " +
                        "FROM Musteriler m JOIN Hesaplar h ON h._musteriID = m._musteriID " +
                        "WHERE m._TC = @tc LIMIT 1", conn))
                    {
                        cmd.Parameters.AddWithValue("@tc", tc);

                        using (MySqlDataReader dr = cmd.ExecuteReader())
                        {
                            if (!dr.Read()) return false;
                            if (!SifreDogrula(sifre, dr["_Sifre"].ToString())) return false;

                            int musteriID = Convert.ToInt32(dr["_musteriID"]);

                            Hesaplar.Oturum.Kapat();
                            Hesaplar hesap = Hesaplar.Oturum.Aktif;

                            hesap._hesapSahibi.Yukle(musteriID, tc, dr["_adsoyad"].ToString());
                            hesap.Yukle(
                                Convert.ToInt32(dr["_hesapID"]),
                                musteriID,
                                dr["_hesapNo"].ToString(),
                                dr["_IBAN"].ToString(),
                                Convert.ToDecimal(dr["_bakiye"])
                            );
                            return true;
                        }
                    }
                }
            }
            catch
            {
                SonHata = "Veritabanına bağlanılamadı. Lütfen daha sonra tekrar deneyiniz.";
                return false;
            }
        }

        // Kayıt Olma -> KayitOl(parameters) fonksiyonu
        public bool KayitOl(Hesaplar yeni, string sifre)
        {
            SonHata = "";
            Musteriler m = yeni._hesapSahibi;

            if (!TcGecerliMi(m._TC))
            {
                SonHata = "Geçersiz TC Kimlik Numarası.";
                return false;
            }
            if (string.IsNullOrWhiteSpace(m._adsoyad) || m._adsoyad.Length > 100)
            {
                SonHata = "Geçersiz ad soyad.";
                return false;
            }
            if (!SifreKuraliGecerliMi(sifre))
            {
                return false;
            }

            try
            {
                using (MySqlConnection conn = db.baglanti())
                {
                    using (MySqlTransaction tr = conn.BeginTransaction())
                    {
                        try
                        {
                            using (MySqlCommand kontrol = new MySqlCommand("SELECT COUNT(*) FROM Musteriler WHERE _TC = @tc", conn, tr))
                            {
                                kontrol.Parameters.AddWithValue("@tc", m._TC);
                                if (Convert.ToInt32(kontrol.ExecuteScalar()) > 0)
                                {
                                    tr.Rollback();
                                    SonHata = "Bu TC Kimlik Numarası ile zaten bir hesap var.";
                                    return false;
                                }
                            }

                            int musteriID;
                            using (MySqlCommand cmd1 = new MySqlCommand("INSERT INTO Musteriler (_TC, _adsoyad, _Sifre) VALUES (@tc, @adsoyad, @sifre)", conn, tr))
                            {
                                cmd1.Parameters.AddWithValue("@tc", m._TC);
                                cmd1.Parameters.AddWithValue("@adsoyad", m._adsoyad);
                                cmd1.Parameters.AddWithValue("@sifre", SifreHashle(sifre));
                                cmd1.ExecuteNonQuery();
                                musteriID = (int)cmd1.LastInsertedId;
                            }

                            string hesapNo;
                            string iban;
                            int deneme = 0;
                            do
                            {
                                hesapNo = RakamUret(14);
                                iban = IbanUret();
                                deneme++;
                            }
                            while (HesapVarMi(conn, tr, hesapNo, iban) && deneme < 10);

                            int hesapID;
                            using (MySqlCommand cmd2 = new MySqlCommand("INSERT INTO Hesaplar (_musteriID, _hesapNo, _IBAN, _bakiye) VALUES (@mid, @no, @iban, 0)", conn, tr))
                            {
                                cmd2.Parameters.AddWithValue("@mid", musteriID);
                                cmd2.Parameters.AddWithValue("@no", hesapNo);
                                cmd2.Parameters.AddWithValue("@iban", iban);
                                cmd2.ExecuteNonQuery();
                                hesapID = (int)cmd2.LastInsertedId;
                            }

                            tr.Commit();

                            m.Yukle(musteriID, m._TC, m._adsoyad, sifre);
                            yeni.Yukle(hesapID, musteriID, hesapNo, iban, 0);
                            return true;
                        }
                        catch
                        {
                            tr.Rollback();
                            SonHata = "Kayıt yapılamadı. Lütfen tekrar deneyiniz.";
                            return false;
                        }
                    }
                }
            }
            catch
            {
                SonHata = "Veritabanına bağlanılamadı. Lütfen daha sonra tekrar deneyiniz.";
                return false;
            }
        }

        // Şifremi unuttum / şifre yenileme --> SifreYenile(parameters)
        // Kurallar: şifre kuralına uymalı, eski şifreyle aynı olamaz, iki yenileme arası 24 saat olmalı.
        public bool SifreYenile(string tc, string adSoyad, string yeniSifre)
        {
            SonHata = "";

            tc = (tc ?? "").Trim();
            adSoyad = Regex.Replace((adSoyad ?? "").Trim(), @"\s+", " ");

            if (!TcGecerliMi(tc))
            {
                SonHata = "Geçersiz TC Kimlik Numarası.";
                return false;
            }
            if (adSoyad.Length == 0 || adSoyad.Length > 100)
            {
                SonHata = "Lütfen ad soyad giriniz.";
                return false;
            }
            if (!SifreKuraliGecerliMi(yeniSifre))
            {
                return false;
            }

            try
            {
                using (MySqlConnection conn = db.baglanti())
                {
                    using (MySqlTransaction tr = conn.BeginTransaction())
                    {
                        try
                        {
                            int musteriID = 0;
                            string eskiKayit = "";
                            bool tarihVar = false;
                            long gecenSaniye = 0;

                            // 'Türkiye Cumhuriyeti' Kimlik Numarası ve ad soyad eşleşen müşteriyi bul, satırı kilitle (aynı anda iki yenileme olmasın)
                            using (MySqlCommand cmdBul = new MySqlCommand(
                                "SELECT _musteriID, _sifre, " +
                                "IF(_sifreTarih IS NULL, NULL, TIMESTAMPDIFF(SECOND, _sifreTarih, NOW())) AS _gecen " +
                                "FROM Musteriler WHERE _TC = @tc AND TRIM(_adsoyad) = @adsoyad LIMIT 1 FOR UPDATE", conn, tr))
                            {
                                cmdBul.Parameters.AddWithValue("@tc", tc);
                                cmdBul.Parameters.AddWithValue("@adsoyad", adSoyad);

                                using (MySqlDataReader dr = cmdBul.ExecuteReader())
                                {
                                    if (dr.Read())
                                    {
                                        musteriID = Convert.ToInt32(dr["_musteriID"]);
                                        eskiKayit = dr["_sifre"].ToString();
                                        if (dr["_gecen"] != DBNull.Value)
                                        {
                                            tarihVar = true;
                                            gecenSaniye = Convert.ToInt64(dr["_gecen"]);
                                        }
                                    }
                                }
                            }

                            if (musteriID == 0)
                            {
                                tr.Rollback();
                                SonHata = "Bilgiler eşleşmedi. TC Kimlik Numarası veya Ad Soyad hatalı.";
                                return false;
                            }

                            // 24 saat kuralı (süre veritabanınızın saatine göre hesaplanır - kullanılan veritabanı: MySql)
                            long beklemeSaniye = SifreYenilemeBeklemeSaat * 3600L;
                            if (tarihVar && gecenSaniye < beklemeSaniye)
                            {
                                long kalanSaat = (beklemeSaniye - gecenSaniye + 3599) / 3600;
                                tr.Rollback();
                                SonHata = "Şifrenizi son " + SifreYenilemeBeklemeSaat + " saat içinde yenilediniz. " +
                                          "Yeniden yenilemek için yaklaşık " + kalanSaat + " saat bekleyiniz.";
                                return false;
                            }

                            // Yeni şifre eskisiyle aynı olamaz
                            if (SifreDogrula(yeniSifre, eskiKayit))
                            {
                                tr.Rollback();
                                SonHata = "Yeni şifreniz eski şifrenizle aynı olamaz.";
                                return false;
                            }

                            using (MySqlCommand cmdGuncelle = new MySqlCommand(
                                "UPDATE Musteriler SET _sifre = @sifre, _sifreTarih = NOW() WHERE _musteriID = @id", conn, tr))
                            {
                                cmdGuncelle.Parameters.AddWithValue("@sifre", SifreHashle(yeniSifre));
                                cmdGuncelle.Parameters.AddWithValue("@id", musteriID);
                                cmdGuncelle.ExecuteNonQuery();
                            }

                            tr.Commit();
                            return true;
                        }
                        catch
                        {
                            try { tr.Rollback(); } catch { }
                            SonHata = "Şifre yenilenemedi. Lütfen daha sonra tekrar deneyiniz.";
                            return false;
                        }
                    }
                }
            }
            catch
            {
                SonHata = "Veritabanına bağlanılamadı. Lütfen daha sonra tekrar deneyiniz.";
                return false;
            }
        }


        // Para Çekme -> ParaCek(--> Bakiyeİslemi()) fonksiyonu
        public bool ParaCek()
        {
            Hesaplar ben = Hesaplar.Oturum.Aktif;
            return BakiyeIslemi(ben._islemTutari, true);
        }

        // Para Çekme -> ParaCek(--> Bakiyeİslemi()) fonksiyonu
        public bool ParaYatir()
        {
            Hesaplar ben = Hesaplar.Oturum.Aktif;
            return BakiyeIslemi(ben._islemTutari, false);
        }

        // Bakiye İşlemleri --> Bakiyeİslemi(parameters) fonksiyonu
        private bool BakiyeIslemi(decimal tutar, bool cekme)
        {
            SonHata = "";
            if (!TutarGecerliMi(tutar)) return false;

            int hesapID = Hesaplar.Oturum.Aktif._hesapID;
            if (hesapID <= 0)
            {
                SonHata = "Oturum açık değil.";
                return false;
            }

            try
            {
                using (MySqlConnection conn = db.baglanti())
                {
                    using (MySqlTransaction tr = conn.BeginTransaction())
                    {
                        try
                        {
                            string sql = cekme
                                ? "UPDATE Hesaplar SET _bakiye = _bakiye - @tutar WHERE _hesapID = @hid AND _bakiye >= @tutar"
                                : "UPDATE Hesaplar SET _bakiye = _bakiye + @tutar WHERE _hesapID = @hid";

                            using (MySqlCommand cmd1 = new MySqlCommand(sql, conn, tr))
                            {
                                cmd1.Parameters.AddWithValue("@tutar", tutar);
                                cmd1.Parameters.AddWithValue("@hid", hesapID);

                                if (cmd1.ExecuteNonQuery() == 0)
                                {
                                    tr.Rollback();
                                    SonHata = cekme ? "Yetersiz bakiye." : "İşlem gerçekleştirilemedi.";
                                    return false;
                                }
                            }

                            using (MySqlCommand cmd2 = new MySqlCommand("INSERT INTO Islemler (_hesapID, _islemTuru, _tutar, _tarih) VALUES (@hid, @tur, @tutar, NOW())", conn, tr))
                            {
                                cmd2.Parameters.AddWithValue("@hid", hesapID);
                                cmd2.Parameters.AddWithValue("@tur", cekme ? "Çek" : "Yatır");
                                cmd2.Parameters.AddWithValue("@tutar", tutar);
                                cmd2.ExecuteNonQuery();
                            }

                            decimal yeniBakiye;
                            using (MySqlCommand cmd3 = new MySqlCommand("SELECT _bakiye FROM Hesaplar WHERE _hesapID = @hid", conn, tr))
                            {
                                cmd3.Parameters.AddWithValue("@hid", hesapID);
                                yeniBakiye = Convert.ToDecimal(cmd3.ExecuteScalar());
                            }

                            tr.Commit();
                            Hesaplar.Oturum.Aktif.BakiyeGuncelle(yeniBakiye);
                            return true;
                        }
                        catch
                        {
                            tr.Rollback();
                            SonHata = "İşlem sırasında bir hata oluştu.";
                            return false;
                        }
                    }
                }
            }
            catch
            {
                SonHata = "Veritabanına bağlanılamadı. Lütfen daha sonra tekrar deneyiniz.";
                return false;
            }
        }

        // Havale Yapma --> HavaleYap() fonksiyonu
        public bool HavaleYap()
        {
            Hesaplar ben = Hesaplar.Oturum.Aktif;
            decimal tutar = ben._islemTutari;
            string hedef = ben._aliciHedef;

            SonHata = "";
            SonAliciAdSoyad = "";

            if (!TutarGecerliMi(tutar)) return false;
            if (string.IsNullOrWhiteSpace(hedef))
            {
                SonHata = "Lütfen alıcının IBAN veya Hesap No bilgisini giriniz.";
                return false;
            }

            if (ben._hesapID <= 0)
            {
                SonHata = "Oturum açık değil.";
                return false;
            }

            try
            {
                using (MySqlConnection conn = db.baglanti())
                {
                    using (MySqlTransaction tr = conn.BeginTransaction())
                    {
                        try
                        {
                            int aliciHesapID = 0;
                            string aliciIBAN = "";
                            string aliciAd = "";

                            using (MySqlCommand cmdBul = new MySqlCommand(
                                "SELECT h._hesapID, h._IBAN, m._adsoyad FROM Hesaplar h " +
                                "JOIN Musteriler m ON m._musteriID = h._musteriID " +
                                "WHERE h._IBAN = @hedef OR h._hesapNo = @hedef LIMIT 1", conn, tr))
                            {
                                cmdBul.Parameters.AddWithValue("@hedef", hedef);

                                using (MySqlDataReader dr = cmdBul.ExecuteReader())
                                {
                                    if (dr.Read())
                                    {
                                        aliciHesapID = Convert.ToInt32(dr["_hesapID"]);
                                        aliciIBAN = dr["_IBAN"].ToString();
                                        aliciAd = dr["_adsoyad"].ToString();
                                    }
                                }
                            }

                            if (aliciHesapID == 0)
                            {
                                tr.Rollback();
                                SonHata = "Alıcı bulunamadı. IBAN veya Hesap No bilgisini kontrol ediniz.";
                                return false;
                            }
                            if (aliciHesapID == ben._hesapID)
                            {
                                tr.Rollback();
                                SonHata = "Kendi hesabınıza havale yapamazsınız.";
                                return false;
                            }

                            using (MySqlCommand cmd1 = new MySqlCommand("UPDATE Hesaplar SET _bakiye = _bakiye - @tutar WHERE _hesapID = @hid AND _bakiye >= @tutar", conn, tr))
                            {
                                cmd1.Parameters.AddWithValue("@tutar", tutar);
                                cmd1.Parameters.AddWithValue("@hid", ben._hesapID);

                                if (cmd1.ExecuteNonQuery() == 0)
                                {
                                    tr.Rollback();
                                    SonHata = "Yetersiz bakiye.";
                                    return false;
                                }
                            }

                            using (MySqlCommand cmd2 = new MySqlCommand("UPDATE Hesaplar SET _bakiye = _bakiye + @tutar WHERE _hesapID = @hid", conn, tr))
                            {
                                cmd2.Parameters.AddWithValue("@tutar", tutar);
                                cmd2.Parameters.AddWithValue("@hid", aliciHesapID);
                                cmd2.ExecuteNonQuery();
                            }

                            using (MySqlCommand cmd3 = new MySqlCommand("INSERT INTO Islemler (_hesapID, _islemTuru, _tutar, _karsiAdSoyad, _karsiIBAN, _tarih) VALUES (@hid, 'Havale Giden', @tutar, @ad, @iban, NOW())", conn, tr))
                            {
                                cmd3.Parameters.AddWithValue("@hid", ben._hesapID);
                                cmd3.Parameters.AddWithValue("@tutar", tutar);
                                cmd3.Parameters.AddWithValue("@ad", aliciAd);
                                cmd3.Parameters.AddWithValue("@iban", aliciIBAN);
                                cmd3.ExecuteNonQuery();
                            }

                            using (MySqlCommand cmd4 = new MySqlCommand("INSERT INTO Islemler (_hesapID, _islemTuru, _tutar, _karsiAdSoyad, _karsiIBAN, _tarih) VALUES (@hid, 'Havale Gelen', @tutar, @ad, @iban, NOW())", conn, tr))
                            {
                                cmd4.Parameters.AddWithValue("@hid", aliciHesapID);
                                cmd4.Parameters.AddWithValue("@tutar", tutar);
                                cmd4.Parameters.AddWithValue("@ad", ben._hesapSahibi._adsoyad);
                                cmd4.Parameters.AddWithValue("@iban", ben._IBAN);
                                cmd4.ExecuteNonQuery();
                            }

                            decimal yeniBakiye;
                            using (MySqlCommand cmd5 = new MySqlCommand("SELECT _bakiye FROM Hesaplar WHERE _hesapID = @hid", conn, tr))
                            {
                                cmd5.Parameters.AddWithValue("@hid", ben._hesapID);
                                yeniBakiye = Convert.ToDecimal(cmd5.ExecuteScalar());
                            }

                            tr.Commit();
                            ben.BakiyeGuncelle(yeniBakiye);
                            SonAliciAdSoyad = aliciAd;
                            return true;
                        }
                        catch
                        {
                            tr.Rollback();
                            SonHata = "Havale sırasında bir hata oluştu.";
                            return false;
                        }
                    }
                }
            }
            catch
            {
                SonHata = "Veritabanına bağlanılamadı. Lütfen daha sonra tekrar deneyiniz.";
                return false;
            }
        }

        // Son İşlemleri Getirme (Hesap Özeti) --> SonİslemleriGetir() fonksiyonu
        public DataTable SonIslemlerGetir()
        {
            int hesapID = Hesaplar.Oturum.Aktif._hesapID;
            if (hesapID <= 0) return new DataTable();

            DataTable tablo = new DataTable();
            try
            {
                using (MySqlConnection conn = db.baglanti())
                {
                    using (MySqlCommand cmd = new MySqlCommand(
                        "SELECT _islemTuru, _karsiAdSoyad, _karsiIBAN, _tutar, _tarih " +
                        "FROM Islemler WHERE _hesapID = @hid " +
                        "ORDER BY _tarih DESC, _islemID DESC LIMIT 50", conn))
                    {
                        cmd.Parameters.AddWithValue("@hid", hesapID);

                        using (MySqlDataAdapter adapter = new MySqlDataAdapter(cmd))
                        {
                            adapter.Fill(tablo);
                        }
                    }
                }
            }
            catch
            {
                return null;
            }
            return tablo;
        }
    }
}