-- =====================================================================
-- X Bank - veritabanı kurulum betiği (MySQL 8+ / MariaDB 10.5+)
-- Çalıştırma:  mysql -u root -p < xbank_database.sql      (veya phpMyAdmin > İçe Aktar)
-- Uyarı: Betik 'xbank' veritabanındaki tabloları SİLİP yeniden oluşturur.
-- Örnek müşterilerin hepsinin şifresi:  Demo1234
-- Tüm ad, TC, IBAN ve tutarlar uydurmadır; gerçek kişi/hesap değildir.
-- ENGINE=InnoDB; --> Diğer veritabanları için kullanılmıştır.
-- =====================================================================

CREATE DATABASE IF NOT EXISTS xbank
CHARACTER SET utf8mb4 COLLATE utf8mb4_turkish_ci;

USE xbank;

 -- DROP TABLE IF EXISTS Islemler;
 -- DROP TABLE IF EXISTS Hesaplar;
 -- DROP TABLE IF EXISTS Musteriler;

CREATE TABLE Musteriler
(
    _musteriID INT PRIMARY KEY AUTO_INCREMENT,
    _TC        CHAR(11)     NOT NULL UNIQUE CHECK (_TC REGEXP '^[0-9]{11}$'),
    _adsoyad   VARCHAR(100) NOT NULL,
    _sifre     VARCHAR(255) NOT NULL,
    _sifreTarih DATETIME NULL
) ENGINE=InnoDB;

CREATE TABLE Hesaplar
(
    _hesapID   INT PRIMARY KEY AUTO_INCREMENT,
    _musteriID INT           NOT NULL,
    _hesapNo   VARCHAR(14)   NOT NULL UNIQUE,
    _IBAN      VARCHAR(26)   NOT NULL UNIQUE,
    _bakiye    DECIMAL(18,2) NOT NULL DEFAULT 0.00 CHECK (_bakiye >= 0),
    FOREIGN KEY (_musteriID) REFERENCES Musteriler(_musteriID)
) ENGINE=InnoDB;

CREATE TABLE Islemler
(
    _islemID      INT PRIMARY KEY AUTO_INCREMENT,
    _hesapID      INT NOT NULL,
    _islemTuru    ENUM('Çek', 'Yatır', 'Havale Giden', 'Havale Gelen') NOT NULL,
    _tutar        DECIMAL(18,2) NOT NULL CHECK (_tutar > 0),
    _karsiAdSoyad VARCHAR(100) NULL,
    _karsiIBAN    VARCHAR(26)  NULL,
    _tarih        DATETIME NOT NULL DEFAULT CURRENT_TIMESTAMP,
    INDEX idx_islemler_hesap_tarih (_hesapID, _tarih),
    FOREIGN KEY (_hesapID) REFERENCES Hesaplar(_hesapID)
) ENGINE=InnoDB;

-- ---------------------------- Örnek veriler ----------------------------
INSERT INTO Musteriler (_musteriID, _TC, _adsoyad, _Sifre)
VALUES
(1, '24891536738', 'Ayşe Yılmaz',  '10000:OVhT+/2CVzyfavoQfW/deQ==:TVTXSXuxl5D1VhTP0tkYuggpTcOVnxmgZtZcr6hB+LI='),
(2, '37159482616', 'Mehmet Demir', '10000:PxAYJtWE2j9DQZaX5DM3hQ==:uqDq9rhuatOL7uRD3wK9BadhULoM2UA7avruAfi1TwA='),
(3, '49263817550', 'Zeynep Kaya',  '10000:uOSxTrY+v0Q2opU3X1Od6Q==:XrBpIoovbBzgAlWo3PxSNQPWr57stpgPj9EFBQJHa4I='),
(4, '51847293650', 'Caner Öztürk', '10000:Jwk20J6QludTswXSaBtASQ==:AmTljBTmoNfEuSPeRX1JptXxDVnsIwdcjjfqdU23AwU='),
(5, '63928174550', 'Elif Şahin',   '10000:0yb8H6GiL2VZVXzWVpIJAA==:+bYO+WfFB2bWlvjPMmlw/geiL8Z2XxjI/h9eiUfzkMc=');

INSERT INTO Hesaplar (_hesapID, _musteriID, _hesapNo, _IBAN, _bakiye)
VALUES
(1, 1, '23456789012345', 'TR450006200000123456789012',  45250.50),
(2, 2, '34567890123456', 'TR820001000000987654321098',   8750.00),
(3, 3, '45678901234567', 'TR190004600000456123789456', 235000.75),
(4, 4, '56789012345678', 'TR640001500000789456123789',   1420.00),
(5, 5, '67890123456789', 'TR910006400000321654987321',  68900.00);

INSERT INTO Islemler (_hesapID, _islemTuru, _tutar, _karsiAdSoyad, _karsiIBAN)
VALUES
(1, 'Çek',          1500.00, NULL, NULL),
(2, 'Yatır',        2500.00, NULL, NULL),
(3, 'Havale Giden', 12000.00, 'Ahmet Yılmaz', 'TR330006100000012345678901'),
(4, 'Çek',           500.00, NULL, NULL),
(5, 'Yatır',       18400.00, NULL, NULL);