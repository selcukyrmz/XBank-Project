// X Bank - Copyright (c) 2026 Selçuk Yörümez. All rights reserved.
// Yalnızca inceleme ve kişisel deneme amaçlıdır; yeniden yayınlanamaz. Bkz. LICENSE.

using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace xbank.dll
{
    public class Musteriler
    {
        // Değişken tanımı
        public int _musteriID { get; private set; }
        public string _TC { get; private set; }
        public string _adsoyad { get; private set; }
        public string _sifre { get; private set; }

        // Private olduğu için SQL'den güvenli yükleme --> Yukle(parameters) fonksiyonu
        public void Yukle(int id, string tc, string adsoyad, string sifre)
        {
            _musteriID = id;
            _TC = tc;
            _adsoyad = adsoyad;
            _sifre = sifre;
        }

        // Private olduğu için SQL'den güvenli yükleme --> Yukle(parameters) fonksiyonu
        public void Yukle(int id, string tc, string adsoyad)
        {
            _musteriID = id;
            _TC = tc;
            _adsoyad = adsoyad;
        }
    }
}