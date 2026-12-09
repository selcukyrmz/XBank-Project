# 🏦 X Bank

Windows Forms (C#) ve MySQL ile geliştirilmiş, **ATM / internet bankacılığı simülasyonu**. Eğitim amaçlı bir projedir; gerçek bir bankacılık sistemi değildir.

![.NET Framework](https://img.shields.io/badge/.NET%20Framework-4.7.2-512BD4)
![C#](https://img.shields.io/badge/C%23-WinForms-239120)
![MySQL](https://img.shields.io/badge/MySQL-8%2B%20%7C%20MariaDB%2010.5%2B-4479A1)
![License](https://img.shields.io/badge/license-Source--Available%20(Evaluation%20Only)-orange)

## ✨ Özellikler

- **Giriş:** TC Kimlik No + şifre; 3 hatalı denemede oturum kapanır.
- **Kayıt:** TC Kimlik No algoritmasıyla doğrulama, şifre kuralı (8–64 karakter, en az 1 büyük harf, 1 küçük harf, 1 rakam), otomatik hesap no ve IBAN üretimi.
- **Şifremi unuttum:** TC + ad soyad eşleşmesiyle şifre yenileme; eski şifreyle aynı olamaz, iki yenileme arası 24 saat beklenir.
- **Para çekme / yatırma:** Bakiye kontrolü ve işlem başına üst limit (1.000.000.000 TL).
- **Havale:** IBAN veya hesap no ile; gönderen ve alıcı için ayrı kayıt oluşur.
- **Hesap özeti:** Son işlemler, renkli gelir/gider gösterimi, maskelenmiş IBAN.

## 📸 Ekran görüntüleri

<table>
  <tr>
    <td align="center"><b>Giriş</b><br><img src="screenshots/giris.png" width="320"></td>
    <td align="center"><b>Hesap oluştur</b><br><img src="screenshots/hesap-olustur.png" width="320"></td>
    <td align="center"><b>Şifremi unuttum</b><br><img src="screenshots/sifremi-unuttum.png" width="320"></td>
  </tr>
  <tr>
    <td align="center" colspan="2"><b>Ana panel</b><br><img src="screenshots/ana-panel.png" width="480"></td>
    <td align="center"><b>Hesap özeti</b><br><img src="screenshots/hesap-ozeti.png" width="320"></td>
  </tr>
</table>

## 🔐 Güvenlik ve veri bütünlüğü

- Şifreler düz metin saklanmaz; **PBKDF2 (Rfc2898)** ile tuzlanıp hashlenir.
- Tüm SQL sorguları **parametrelidir** (SQL injection'a karşı).
- Para hareketleri **veritabanı transaction'ı** içinde yapılır; şifre yenilemede satır `FOR UPDATE` ile kilitlenir.
- Veritabanında `CHECK` kısıtları vardır (bakiye ≥ 0, tutar > 0, TC 11 haneli).

## 🧱 Mimari

```
XBank-Project/
├── BankProject/          # Windows Forms arayüzü (Giriş, Kayıt, Ana Panel, Hesap Özeti, Şifremi Unuttum)
├── xbank.dll/            # İş mantığı sınıf kitaplığı (ATM işlemleri, DB bağlantısı, modeller)
├── xbank_database.sql    # Veritabanı kurulum betiği + örnek veriler
├── BankProject.slnx
└── LICENSE
```

| Katman | İçerik |
| --- | --- |
| Arayüz (`BankProject`) | WinForms formları |
| İş mantığı (`xbank.dll`) | `Atmİslem`, `DBbaglanti`, `Hesaplar`, `Musteriler` |
| Veri | MySQL: `Musteriler`, `Hesaplar`, `Islemler` |

## 🚀 Kurulum

**Gereksinimler:** Windows, Visual Studio 2022+ (.NET Framework 4.7.2 desteği), MySQL 8+ veya MariaDB 10.5+ (örn. XAMPP).

1. Depoyu klonlayın:
   ```bash
   git clone https://github.com/selcukyrmz/XBank-Project.git
   ```
2. Veritabanını kurun (mevcut `xbank` tablolarını siler ve yeniden oluşturur):
   ```bash
   mysql -u root -p < xbank_database.sql
   ```
   veya phpMyAdmin → *İçe Aktar*.
3. Bağlantı bilgisini `xbank.dll/DBbaglanti.cs` içinde kendi sunucunuza göre düzenleyin:
   ```csharp
   "Server=localhost;Port=3306;Database=xbank;Uid=root;Pwd=;"
   ```
4. `BankProject.slnx` dosyasını Visual Studio'da açın, NuGet paketlerini geri yükleyin ve **BankProject**'i başlangıç projesi olarak çalıştırın.

## 🛠️ Sorun giderme: görseller / arka planlar görünmüyor

Projeyi **ZIP olarak** indirdiyseniz Windows dosyaları "internetten indirilmiş" diye engeller (Mark of the Web). Bu durumda Visual Studio `.resx` içindeki görselleri yükleyemez, arka planlar kaybolur veya proje açılmaz.

**Çözüm (PowerShell):** ZIP'i çıkarmadan önce engeli kaldırın:

```powershell
Unblock-File -Path "$env:USERPROFILE\Downloads\XBank-Project-main.zip"
```

ZIP'i zaten çıkardıysanız klasördeki tüm dosyaların engelini kaldırın:

```powershell
Get-ChildItem -Path "C:\Yol\XBank-Project" -Recurse | Unblock-File
```

Ardından Visual Studio'yu kapatıp projeyi yeniden açın. Elle yapmak için: ZIP'e sağ tık → **Özellikler** → **Engellemeyi kaldır** → **Uygula**.

> `git clone` ile indirirseniz bu sorun yaşanmaz.

## 🧪 Demo hesaplar

Tüm örnek müşterilerin şifresi: **`Demo1234`**

| Ad Soyad | TC Kimlik No |
| --- | --- |
| Ayşe Yılmaz | 24891536738 |
| Mehmet Demir | 37159482616 |
| Zeynep Kaya | 49263817550 |
| Caner Öztürk | 51847293650 |
| Elif Şahin | 63928174550 |

> Tüm ad, TC, IBAN ve tutarlar uydurmadır; gerçek kişi veya hesaplarla ilgisi yoktur.

## 📦 Kullanılan teknolojiler

C# · Windows Forms · .NET Framework 4.7.2 · MySQL / MariaDB · MySql.Data (Connector/NET)

## 🗺️ Yol haritası

- [ ] Bağlantı bilgisini `XBANK_DB` ortam değişkeni / yapılandırma dosyasından okuma
- [ ] Hesap kilitleme (şu an 3 hata sınırı yalnızca arayüz oturumunda)
- [ ] Birden fazla hesap / döviz desteği
- [ ] Birim testleri

## 📄 Lisans

Bu proje **Source-Available (Yalnızca Değerlendirme)** lisansı ile paylaşılmıştır. Kodu inceleyebilir, GitHub üzerinde fork'layabilir ve kendi bilgisayarınızda kişisel, ticari olmayan öğrenme/deneme amacıyla çalıştırabilirsiniz. İzinsiz yeniden yayınlama, ticari kullanım ve gerçek müşteri/finansal verisiyle kullanım yasaktır. Ayrıntılar için [LICENSE](LICENSE) dosyasına bakın.

© 2026 Selçuk Yörümez
