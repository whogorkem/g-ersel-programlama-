using System;
using System.Data;
using Microsoft.Data.Sqlite;
using System.Windows.Forms;

namespace OkulOtomasyonuApp
{
    public partial class OgrenciForm : Form
    {
        public OgrenciForm() { InitializeComponent(); }
        private void OgrenciForm_Load(object sender, EventArgs e) { Listele(); }
        
        private void Listele()
        {
            try
            {
                using (SqliteConnection con = DatabaseHelper.GetConnection()) {
                    con.Open();
                    using (SqliteCommand cmd = new SqliteCommand("SELECT * FROM Ogrenciler", con)) {
                        using (SqliteDataReader reader = cmd.ExecuteReader()) {
                            DataTable dt = new DataTable();
                            dt.Load(reader);
                            dataGridView1.DataSource = dt;
                        }
                    }
                }
            }
            catch (Exception ex) { MessageBox.Show("Hata: " + ex.Message); }
        }

        private void btnEkle_Click(object sender, EventArgs e)
        {
            try
            {
                using (SqliteConnection con = DatabaseHelper.GetConnection()) {
                    con.Open(); SqliteCommand cmd = new SqliteCommand("INSERT INTO Ogrenciler (Ad, Soyad, TCNo, Bolum) VALUES (@p1, @p2, @p3, @p4)", con);
                    cmd.Parameters.AddWithValue("@p1", txtAd.Text); 
                    cmd.Parameters.AddWithValue("@p2", txtSoyad.Text);
                    cmd.Parameters.AddWithValue("@p3", txtTCNo.Text);
                    cmd.Parameters.AddWithValue("@p4", txtBolum.Text);
                    cmd.ExecuteNonQuery(); MessageBox.Show("Öğrenci eklendi."); Listele();
                }
            }
            catch (Exception ex) { MessageBox.Show("Hata: " + ex.Message); }
        }

        private void btnGuncelle_Click(object sender, EventArgs e)
        {
            if (lblSeciliID.Text == "") return;
            try
            {
                using (SqliteConnection con = DatabaseHelper.GetConnection()) {
                    con.Open(); SqliteCommand cmd = new SqliteCommand("UPDATE Ogrenciler SET Ad=@p1, Soyad=@p2, TCNo=@p3, Bolum=@p4 WHERE OgrenciID=@id", con);
                    cmd.Parameters.AddWithValue("@p1", txtAd.Text); 
                    cmd.Parameters.AddWithValue("@p2", txtSoyad.Text);
                    cmd.Parameters.AddWithValue("@p3", txtTCNo.Text);
                    cmd.Parameters.AddWithValue("@p4", txtBolum.Text);
                    cmd.Parameters.AddWithValue("@id", lblSeciliID.Text);
                    cmd.ExecuteNonQuery(); MessageBox.Show("Güncellendi."); Listele();
                }
            }
            catch (Exception ex) { MessageBox.Show("Hata: " + ex.Message); }
        }

        private void btnSil_Click(object sender, EventArgs e)
        {
            if (lblSeciliID.Text == "") return;
            try
            {
                using (SqliteConnection con = DatabaseHelper.GetConnection()) {
                    con.Open(); SqliteCommand cmd = new SqliteCommand("DELETE FROM Ogrenciler WHERE OgrenciID=@id", con);
                    cmd.Parameters.AddWithValue("@id", lblSeciliID.Text); cmd.ExecuteNonQuery(); MessageBox.Show("Silindi."); Listele();
                }
            }
            catch (Exception ex) { MessageBox.Show("Hata: " + ex.Message); }
        }

        private void dataGridView1_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0) {
                DataGridViewRow row = dataGridView1.Rows[e.RowIndex];
                lblSeciliID.Text = row.Cells["OgrenciID"].Value.ToString();
                txtAd.Text = row.Cells["Ad"].Value.ToString();
                txtSoyad.Text = row.Cells["Soyad"].Value.ToString();
                txtTCNo.Text = row.Cells["TCNo"].Value.ToString();
                txtBolum.Text = row.Cells["Bolum"].Value.ToString();
            }
        }
    }
}
