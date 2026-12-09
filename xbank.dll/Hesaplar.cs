// X Bank - Copyright (c) 2026 Selçuk Yörümez. All rights reserved.
// Yalnızca inceleme ve kişisel deneme amaçlıdır; yeniden yayınlanamaz. Bkz. LICENSE.

using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;


namespace xbank.dll
{
    public class Hesaplar
    {
        // Değişken tanımı
        public int _hesapID { get; private set; }
        public int _musteriID { get; private set; }
        public string _hesapNo { get; private set; }
        public string _IBAN { get; private set; }
        public decimal _bakiye { get; private set; }
        public decimal _islemTutari { get; set; }
        public string _aliciHedef { get; set; }
        public Musteriler _hesapSahibi { get; private set; } = new Musteriler();

        // Private olduğu için SQL'den güvenli yükleme --> Yukle(parameters) fonksiyonu
        public void Yukle(int hesapid, int musterid, string hesapno, string iban, decimal bakiye)
        {
            _hesapID = hesapid;
            _musteriID = musterid;
            _hesapNo = hesapno;
            _IBAN = iban;
            _bakiye = bakiye;
        }

        // Bakiye güncelleme --> BakiyeGuncelle(parameter) fonksiyonu
        public void BakiyeGuncelle(decimal yeniBakiye)
        {
            _bakiye = yeniBakiye;
        }

        // Aktif hesap oturumu --> Oturum() fonksiyonu --> Hesaplar 'Aktif' yeni sınıf açılımı --> Hesap kapatma --> Kapat() fonksiyonu
        public static class Oturum
        {
            public static Hesaplar Aktif { get; set; } = new Hesaplar();

            public static void Kapat()
            {
                Aktif = new Hesaplar();
            }
        }
    }
}