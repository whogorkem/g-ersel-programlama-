using System;
using System.Data;
using Microsoft.Data.Sqlite;
using System.Windows.Forms;

namespace OkulOtomasyonuApp
{
    public partial class SinavForm : Form
    {
        public SinavForm() { InitializeComponent(); }
        private void SinavForm_Load(object sender, EventArgs e) { Listele(); }
        
        private void Listele()
        {
            try
            {
                using (SqliteConnection con = DatabaseHelper.GetConnection()) {
                    con.Open();
                    using (SqliteCommand cmd = new SqliteCommand("SELECT * FROM Sinavlar", con)) {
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
                    con.Open(); SqliteCommand cmd = new SqliteCommand("INSERT INTO Sinavlar (DersID, SinavTarihi, GozetmenID, Aciklama) VALUES (@p1, @p2, @p3, @p4)", con);
                    cmd.Parameters.AddWithValue("@p1", string.IsNullOrEmpty(txtDersID.Text) ? DBNull.Value : int.Parse(txtDersID.Text)); 
                    cmd.Parameters.AddWithValue("@p2", dtpTarih.Value.ToString("yyyy-MM-dd"));
                    cmd.Parameters.AddWithValue("@p3", string.IsNullOrEmpty(txtGozetmenID.Text) ? DBNull.Value : int.Parse(txtGozetmenID.Text));
                    cmd.Parameters.AddWithValue("@p4", txtAciklama.Text);
                    cmd.ExecuteNonQuery(); MessageBox.Show("Sınav eklendi."); Listele();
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
                    con.Open(); SqliteCommand cmd = new SqliteCommand("UPDATE Sinavlar SET DersID=@p1, SinavTarihi=@p2, GozetmenID=@p3, Aciklama=@p4 WHERE SinavID=@id", con);
                    cmd.Parameters.AddWithValue("@p1", string.IsNullOrEmpty(txtDersID.Text) ? DBNull.Value : int.Parse(txtDersID.Text)); 
                    cmd.Parameters.AddWithValue("@p2", dtpTarih.Value.ToString("yyyy-MM-dd"));
                    cmd.Parameters.AddWithValue("@p3", string.IsNullOrEmpty(txtGozetmenID.Text) ? DBNull.Value : int.Parse(txtGozetmenID.Text));
                    cmd.Parameters.AddWithValue("@p4", txtAciklama.Text);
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
                    con.Open(); SqliteCommand cmd = new SqliteCommand("DELETE FROM Sinavlar WHERE SinavID=@id", con);
                    cmd.Parameters.AddWithValue("@id", lblSeciliID.Text); cmd.ExecuteNonQuery(); MessageBox.Show("Silindi."); Listele();
                }
            }
            catch (Exception ex) { MessageBox.Show("Hata: " + ex.Message); }
        }

        private void dataGridView1_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0) {
                DataGridViewRow row = dataGridView1.Rows[e.RowIndex];
                lblSeciliID.Text = row.Cells["SinavID"].Value.ToString();
                txtDersID.Text = row.Cells["DersID"].Value.ToString();
                txtGozetmenID.Text = row.Cells["GozetmenID"].Value.ToString();
                txtAciklama.Text = row.Cells["Aciklama"].Value.ToString();
            }
        }
    }
}
