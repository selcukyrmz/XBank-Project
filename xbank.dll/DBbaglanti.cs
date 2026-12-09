// X Bank - Copyright (c) 2026 Selçuk Yörümez. All rights reserved.
// Yalnızca inceleme ve kişisel deneme amaçlıdır; yeniden yayınlanamaz. Bkz. LICENSE.

using MySql.Data.MySqlClient;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace xbank.dll
{
    public class DBbaglanti
    {
        // Varsayılan bağlantı bilgisi yerel (XAMPP) kurulum içindir. Kendi sunucunuza göre düzenleyin.
        private readonly string db =
            "Server=localhost;Port=3306;Database=xbank;Uid=root;Pwd=;"; // Kendi database yolunuzu giriniz.
        public MySqlConnection baglanti()
        {
            MySqlConnection conn = new MySqlConnection(db);
            conn.Open();
            return conn;
        }
    }
}