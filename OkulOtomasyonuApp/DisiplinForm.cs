using System;
using System.Data;
using Microsoft.Data.Sqlite;
using System.Windows.Forms;

namespace OkulOtomasyonuApp
{
    public partial class DisiplinForm : Form
    {
        public DisiplinForm() { InitializeComponent(); }
        private void DisiplinForm_Load(object sender, EventArgs e) { Listele(); }
        
        private void Listele()
        {
            try
            {
                using (SqliteConnection con = DatabaseHelper.GetConnection()) {
                    con.Open();
                    using (SqliteCommand cmd = new SqliteCommand("SELECT * FROM DisiplinKurulu", con)) {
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
                    con.Open(); SqliteCommand cmd = new SqliteCommand("INSERT INTO DisiplinKurulu (OgrenciID, OlayTarihi, Aciklama, CezaKarari) VALUES (@p1, @p2, @p3, @p4)", con);
                    cmd.Parameters.AddWithValue("@p1", string.IsNullOrEmpty(txtOgrenciID.Text) ? DBNull.Value : int.Parse(txtOgrenciID.Text)); 
                    cmd.Parameters.AddWithValue("@p2", dtpTarih.Value.ToString("yyyy-MM-dd"));
                    cmd.Parameters.AddWithValue("@p3", txtAciklama.Text);
                    cmd.Parameters.AddWithValue("@p4", txtCeza.Text);
                    cmd.ExecuteNonQuery(); MessageBox.Show("Disiplin kaydı eklendi."); Listele();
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
                    con.Open(); SqliteCommand cmd = new SqliteCommand("UPDATE DisiplinKurulu SET OgrenciID=@p1, OlayTarihi=@p2, Aciklama=@p3, CezaKarari=@p4 WHERE CezaID=@id", con);
                    cmd.Parameters.AddWithValue("@p1", string.IsNullOrEmpty(txtOgrenciID.Text) ? DBNull.Value : int.Parse(txtOgrenciID.Text)); 
                    cmd.Parameters.AddWithValue("@p2", dtpTarih.Value.ToString("yyyy-MM-dd"));
                    cmd.Parameters.AddWithValue("@p3", txtAciklama.Text);
                    cmd.Parameters.AddWithValue("@p4", txtCeza.Text);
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
                    con.Open(); SqliteCommand cmd = new SqliteCommand("DELETE FROM DisiplinKurulu WHERE CezaID=@id", con);
                    cmd.Parameters.AddWithValue("@id", lblSeciliID.Text); cmd.ExecuteNonQuery(); MessageBox.Show("Silindi."); Listele();
                }
            }
            catch (Exception ex) { MessageBox.Show("Hata: " + ex.Message); }
        }

        private void dataGridView1_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0) {
                DataGridViewRow row = dataGridView1.Rows[e.RowIndex];
                lblSeciliID.Text = row.Cells["CezaID"].Value.ToString();
                txtOgrenciID.Text = row.Cells["OgrenciID"].Value.ToString();
                txtAciklama.Text = row.Cells["Aciklama"].Value.ToString();
                txtCeza.Text = row.Cells["CezaKarari"].Value.ToString();
            }
        }
    }
}
