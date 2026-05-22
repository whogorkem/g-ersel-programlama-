using System;
using System.Windows.Forms;

namespace OkulOtomasyonuApp
{
    internal static class Program
    {
        [STAThread]
        static void Main()
        {
            ApplicationConfiguration.Initialize();
            
            // Program başlarken SQLite veritabanını hazırla
            DatabaseHelper.InitializeDatabase();
            
            SifreForm loginForm = new SifreForm();
            if (loginForm.ShowDialog() == DialogResult.OK)
            {
                Application.Run(new MainForm());
            }
            else
            {
                Application.Exit();
            }
        }
    }
}