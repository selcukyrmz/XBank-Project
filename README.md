<div align="center">

# 🏦 X Bank

**C# Windows Forms ve MySQL ile geliştirilmiş ATM / bankacılık simülasyonu**

Giriş · Kayıt · Para çekme / yatırma · Havale · Hesap özeti

![.NET Framework](https://img.shields.io/badge/.NET%20Framework-4.7.2-512BD4?style=for-the-badge)
![C#](https://img.shields.io/badge/C%23-WinForms-239120?style=for-the-badge)
![MySQL](https://img.shields.io/badge/MySQL-8%2B-4479A1?style=for-the-badge&logo=mysql&logoColor=white)
![Lisans](https://img.shields.io/badge/Lisans-Source--Available-orange?style=for-the-badge)

[Özellikler](#-özellikler) · [Ekranlar](#-ekranlar) · [Mimari](#-mimari) · [Kurulum](#-hızlı-başlangıç) · [Lisans](#-lisans)

<br>

<img src="screenshots/giris.png" alt="X Bank giriş ekranı" width="85%">

</div>

<br>

> **Not:** Eğitim amaçlı bir simülasyondur. Gerçek bir bankacılık sistemi değildir; gerçek para veya kişisel veriyle kullanılmamalıdır.

## ✨ Özellikler

| | Özellik | Detay |
| :-: | --- | --- |
| 🔑 | **Giriş** | TC Kimlik No + şifre. 3 hatalı denemede uygulama kapanır. |
| 📝 | **Kayıt** | TC Kimlik No algoritmasıyla doğrulama, şifre kuralı (8–64 karakter, büyük/küçük harf ve rakam), otomatik hesap no ve IBAN. |
| 🔄 | **Şifre yenileme** | TC + ad soyad eşleşmesi gerekir. Eski şifre tekrar kullanılamaz, iki yenileme arası 24 saat beklenir. |
| 💸 | **Para çekme / yatırma** | Bakiye kontrolü, işlem başına 1.000.000.000 TL üst limit. |
| 🔁 | **Havale** | IBAN veya hesap no ile. Gönderen ve alıcıda ayrı işlem kaydı oluşur. |
| 📄 | **Hesap özeti** | Son işlemler, gelir/gider renkleri, maskelenmiş IBAN. |

## 📸 Ekranlar

<table>
  <tr>
    <td align="center"><b>Ana panel</b><br><img src="screenshots/ana-panel.png" width="400"></td>
    <td align="center"><b>Hesap özeti</b><br><img src="screenshots/hesap-ozeti.png" width="400"></td>
  </tr>
  <tr>
    <td align="center"><b>Hesap oluştur</b><br><img src="screenshots/hesap-olustur.png" width="400"></td>
    <td align="center"><b>Şifremi unuttum</b><br><img src="screenshots/sifremi-unuttum.png" width="400"></td>
  </tr>
</table>

## 🧱 Mimari

```mermaid
flowchart LR
    A["BankProject<br/>Windows Forms arayüzü"] --> B["xbank.dll<br/>İş mantığı"]
    B --> C[("MySQL<br/>xbank")]
```

```mermaid
erDiagram
    Musteriler ||--o{ Hesaplar : "sahip"
    Hesaplar   ||--o{ Islemler : "hareket"
    Musteriler { int musteriID PK  char TC  string adsoyad  string sifre }
    Hesaplar   { int hesapID PK  string hesapNo  string IBAN  decimal bakiye }
    Islemler   { int islemID PK  enum islemTuru  decimal tutar  datetime tarih }
```

**Güvenlik ve veri bütünlüğü**

- Şifreler düz metin saklanmaz: **PBKDF2** ile rastgele tuz kullanılarak hashlenir (10.000 iterasyon).
- Tüm SQL sorguları **parametrelidir**.
- Para hareketleri **transaction** içinde yapılır; işlem ya tamamen gerçekleşir ya hiç gerçekleşmez.
- Veritabanı kısıtları: bakiye ≥ 0, tutar > 0, TC 11 haneli.

## 🚀 Hızlı başlangıç

**Gereksinimler:** Windows · Visual Studio 2022+ (.NET Framework 4.7.2) · MySQL 8+ veya MariaDB 10.5+ (örn. XAMPP)

```bash
# 1. Projeyi indirin
git clone https://github.com/selcukyrmz/XBank-Project.git

# 2. Veritabanını kurun (mevcut 'xbank' tablolarını siler ve yeniden oluşturur)
mysql -u root -p < xbank_database.sql
```

3. Gerekirse `xbank.dll/DBbaglanti.cs` içindeki bağlantı bilgisini kendi sunucunuza göre düzenleyin.
4. `BankProject.slnx` dosyasını Visual Studio'da açın ve **BankProject**'i çalıştırın.

<details>
<summary><b>🧪 Demo hesaplar</b> (hepsinin şifresi <code>Demo1234</code>)</summary>

<br>

| Ad Soyad | TC Kimlik No |
| --- | --- |
| Ayşe Yılmaz | 24891536738 |
| Mehmet Demir | 37159482616 |
| Zeynep Kaya | 49263817550 |
| Caner Öztürk | 51847293650 |
| Elif Şahin | 63928174550 |

Tüm ad, TC, IBAN ve tutarlar uydurmadır.

</details>

<details>
<summary><b>🛠️ Görseller / arka planlar görünmüyor mu?</b></summary>

<br>

Projeyi **ZIP olarak** indirdiyseniz Windows dosyaları "internetten indirilmiş" diye engeller ve Visual Studio `.resx` içindeki görselleri yükleyemez. ZIP'i çıkarmadan önce PowerShell'de engeli kaldırın:

```powershell
Unblock-File -Path "$env:USERPROFILE\Downloads\XBank-Project-main.zip"
```

Zaten çıkardıysanız:

```powershell
Get-ChildItem -Path "C:\Yol\XBank-Project" -Recurse | Unblock-File
```

`git clone` ile indirirseniz bu sorun yaşanmaz.

</details>

## 🗺️ Yol haritası

- [ ] Bağlantı bilgisini ortam değişkeni / yapılandırma dosyasından okuma
- [ ] Hesap kilitleme (3 hata sınırı şu an yalnızca arayüzde)
- [ ] Birden fazla hesap ve döviz desteği
- [ ] Birim testleri

## 📄 Lisans

**Source-Available (Yalnızca Değerlendirme)** lisansı ile paylaşılmıştır. Kodu inceleyebilir, fork'layabilir ve kendi bilgisayarınızda kişisel, ticari olmayan amaçla çalıştırabilirsiniz. İzinsiz yeniden yayınlama, ticari kullanım ve gerçek veriyle kullanım yasaktır. Ayrıntılar: [LICENSE](LICENSE)

İzin talepleri için: [selcukyrmz@gmail.com](mailto:selcukyrmz@gmail.com)

<div align="center">

© 2026 Selçuk Yörümez

</div>
