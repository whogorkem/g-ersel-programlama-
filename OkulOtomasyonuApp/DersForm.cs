using System;
using System.Data;
using Microsoft.Data.Sqlite;
using System.Windows.Forms;

namespace OkulOtomasyonuApp
{
    public partial class DersForm : Form
    {
        public DersForm() { InitializeComponent(); }
        private void DersForm_Load(object sender, EventArgs e) { Listele(); }
        
        private void Listele()
        {
            try
            {
                using (SqliteConnection con = DatabaseHelper.GetConnection()) {
                    con.Open();
                    using (SqliteCommand cmd = new SqliteCommand("SELECT * FROM Dersler", con)) {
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
                    con.Open(); SqliteCommand cmd = new SqliteCommand("INSERT INTO Dersler (DersAd, Kredi, OgretmenID) VALUES (@p1, @p2, @p3)", con);
                    cmd.Parameters.AddWithValue("@p1", txtDersAd.Text); 
                    
                    if (int.TryParse(txtKredi.Text, out int kredi)) cmd.Parameters.AddWithValue("@p2", kredi);
                    else cmd.Parameters.AddWithValue("@p2", DBNull.Value);

                    if (int.TryParse(txtOgretmenID.Text, out int ogretmenID)) cmd.Parameters.AddWithValue("@p3", ogretmenID);
                    else cmd.Parameters.AddWithValue("@p3", DBNull.Value);

                    cmd.ExecuteNonQuery(); MessageBox.Show("Ders eklendi."); Listele();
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
                    con.Open(); SqliteCommand cmd = new SqliteCommand("UPDATE Dersler SET DersAd=@p1, Kredi=@p2, OgretmenID=@p3 WHERE DersID=@id", con);
                    cmd.Parameters.AddWithValue("@p1", txtDersAd.Text); 
                    
                    if (int.TryParse(txtKredi.Text, out int kredi)) cmd.Parameters.AddWithValue("@p2", kredi);
                    else cmd.Parameters.AddWithValue("@p2", DBNull.Value);

                    if (int.TryParse(txtOgretmenID.Text, out int ogretmenID)) cmd.Parameters.AddWithValue("@p3", ogretmenID);
                    else cmd.Parameters.AddWithValue("@p3", DBNull.Value);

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
                    con.Open(); SqliteCommand cmd = new SqliteCommand("DELETE FROM Dersler WHERE DersID=@id", con);
                    cmd.Parameters.AddWithValue("@id", lblSeciliID.Text); cmd.ExecuteNonQuery(); MessageBox.Show("Silindi."); Listele();
                }
            }
            catch (Exception ex) { MessageBox.Show("Hata: " + ex.Message); }
        }

        private void dataGridView1_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0) {
                DataGridViewRow row = dataGridView1.Rows[e.RowIndex];
                lblSeciliID.Text = row.Cells["DersID"].Value?.ToString() ?? "";
                txtDersAd.Text = row.Cells["DersAd"].Value?.ToString() ?? "";
                txtKredi.Text = row.Cells["Kredi"].Value?.ToString() ?? "";
                txtOgretmenID.Text = row.Cells["OgretmenID"].Value?.ToString() ?? "";
            }
        }

        private void btnGeri_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}
