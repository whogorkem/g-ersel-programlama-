using System;
using System.Data;
using Microsoft.Data.Sqlite;
using System.Windows.Forms;

namespace OkulOtomasyonuApp
{
    public partial class OgretmenForm : Form
    {
        public OgretmenForm() { InitializeComponent(); }
        private void OgretmenForm_Load(object sender, EventArgs e) { Listele(); }
        
        private void Listele()
        {
            try
            {
                using (SqliteConnection con = DatabaseHelper.GetConnection()) {
                    con.Open();
                    using (SqliteCommand cmd = new SqliteCommand("SELECT * FROM Ogretmenler", con)) {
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
                    con.Open(); SqliteCommand cmd = new SqliteCommand("INSERT INTO Ogretmenler (Ad, Soyad, TCNo, Brans) VALUES (@p1, @p2, @p3, @p4)", con);
                    cmd.Parameters.AddWithValue("@p1", txtAd.Text); 
                    cmd.Parameters.AddWithValue("@p2", txtSoyad.Text);
                    cmd.Parameters.AddWithValue("@p3", txtTCNo.Text);
                    cmd.Parameters.AddWithValue("@p4", txtBrans.Text);
                    cmd.ExecuteNonQuery(); MessageBox.Show("Öğretmen eklendi."); Listele();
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
                    con.Open(); SqliteCommand cmd = new SqliteCommand("UPDATE Ogretmenler SET Ad=@p1, Soyad=@p2, TCNo=@p3, Brans=@p4 WHERE OgretmenID=@id", con);
                    cmd.Parameters.AddWithValue("@p1", txtAd.Text); 
                    cmd.Parameters.AddWithValue("@p2", txtSoyad.Text);
                    cmd.Parameters.AddWithValue("@p3", txtTCNo.Text);
                    cmd.Parameters.AddWithValue("@p4", txtBrans.Text);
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
                    con.Open(); SqliteCommand cmd = new SqliteCommand("DELETE FROM Ogretmenler WHERE OgretmenID=@id", con);
                    cmd.Parameters.AddWithValue("@id", lblSeciliID.Text); cmd.ExecuteNonQuery(); MessageBox.Show("Silindi."); Listele();
                }
            }
            catch (Exception ex) { MessageBox.Show("Hata: " + ex.Message); }
        }

        private void dataGridView1_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0) {
                DataGridViewRow row = dataGridView1.Rows[e.RowIndex];
                lblSeciliID.Text = row.Cells["OgretmenID"].Value.ToString();
                txtAd.Text = row.Cells["Ad"].Value.ToString();
                txtSoyad.Text = row.Cells["Soyad"].Value.ToString();
                txtTCNo.Text = row.Cells["TCNo"].Value.ToString();
                txtBrans.Text = row.Cells["Brans"].Value.ToString();
            }
        }
    }
}
