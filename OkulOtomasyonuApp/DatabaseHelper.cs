using System;
using System.IO;
using Microsoft.Data.Sqlite;

namespace OkulOtomasyonuApp
{
    public class DatabaseHelper
    {
        private static readonly string dbFileName = "OkulOtomasyonu.db";
        private static readonly string connectionString = $"Data Source={dbFileName}";

        public static SqliteConnection GetConnection()
        {
            return new SqliteConnection(connectionString);
        }

        public static void InitializeDatabase()
        {
            using (var con = GetConnection())
            {
                con.Open();
                
                // Öğrenciler Tablosu
                string ogrencilerTable = @"
                    CREATE TABLE IF NOT EXISTS Ogrenciler (
                        OgrenciID INTEGER PRIMARY KEY AUTOINCREMENT,
                        OkulNo TEXT NOT NULL UNIQUE,
                        Ad TEXT NOT NULL,
                        Soyad TEXT NOT NULL,
                        Telefon TEXT
                    );";
                using (var cmd = new SqliteCommand(ogrencilerTable, con)) { cmd.ExecuteNonQuery(); }

                // Öğretmenler Tablosu
                string ogretmenlerTable = @"
                    CREATE TABLE IF NOT EXISTS Ogretmenler (
                        OgretmenID INTEGER PRIMARY KEY AUTOINCREMENT,
                        Ad TEXT NOT NULL,
                        Soyad TEXT NOT NULL,
                        TCKimlikNo TEXT,
                        Brans TEXT,
                        Telefon TEXT
                    );";
                using (var cmd = new SqliteCommand(ogretmenlerTable, con)) { cmd.ExecuteNonQuery(); }

                // Notlar Tablosu (Ortalama alanı SQLite'ta trigger ile hesaplanabilir veya basitçe formda hesaplanıp eklenebilir. Şimdilik sadece alanlar).
                string notlarTable = @"
                    CREATE TABLE IF NOT EXISTS Notlar (
                        NotID INTEGER PRIMARY KEY AUTOINCREMENT,
                        OgrenciID INTEGER,
                        DersID INTEGER,
                        Donem TEXT,
                        VizeNotu REAL,
                        FinalNotu REAL
                    );";
                using (var cmd = new SqliteCommand(notlarTable, con)) { cmd.ExecuteNonQuery(); }
                // Dersler Tablosu
                string derslerTable = @"
                    CREATE TABLE IF NOT EXISTS Dersler (
                        DersID INTEGER PRIMARY KEY AUTOINCREMENT,
                        DersAd TEXT NOT NULL,
                        Kredi INTEGER,
                        OgretmenID INTEGER
                    );";
                using (var cmd = new SqliteCommand(derslerTable, con)) { cmd.ExecuteNonQuery(); }

                // Sınıflar Tablosu
                string siniflarTable = @"
                    CREATE TABLE IF NOT EXISTS Siniflar (
                        SinifID INTEGER PRIMARY KEY AUTOINCREMENT,
                        SinifAd TEXT NOT NULL,
                        Kapasite INTEGER,
                        RehberOgretmenID INTEGER
                    );";
                using (var cmd = new SqliteCommand(siniflarTable, con)) { cmd.ExecuteNonQuery(); }

                // Devamsızlıklar Tablosu
                string devamsizliklarTable = @"
                    CREATE TABLE IF NOT EXISTS Devamsizliklar (
                        DevamsizlikID INTEGER PRIMARY KEY AUTOINCREMENT,
                        OgrenciID INTEGER,
                        DersID INTEGER,
                        Tarih TEXT,
                        Durum TEXT
                    );";
                using (var cmd = new SqliteCommand(devamsizliklarTable, con)) { cmd.ExecuteNonQuery(); }

                // Sınavlar Tablosu
                string sinavlarTable = @"
                    CREATE TABLE IF NOT EXISTS Sinavlar (
                        SinavID INTEGER PRIMARY KEY AUTOINCREMENT,
                        DersID INTEGER,
                        SinavTarihi TEXT,
                        GozetmenID INTEGER,
                        Aciklama TEXT
                    );";
                using (var cmd = new SqliteCommand(sinavlarTable, con)) { cmd.ExecuteNonQuery(); }

                // Disiplin Kurulu Tablosu
                string disiplinTable = @"
                    CREATE TABLE IF NOT EXISTS DisiplinKurulu (
                        CezaID INTEGER PRIMARY KEY AUTOINCREMENT,
                        OgrenciID INTEGER,
                        OlayTarihi TEXT,
                        Aciklama TEXT,
                        CezaKarari TEXT
                    );";
                using (var cmd = new SqliteCommand(disiplinTable, con)) { cmd.ExecuteNonQuery(); }
            }
        }
    }
}
