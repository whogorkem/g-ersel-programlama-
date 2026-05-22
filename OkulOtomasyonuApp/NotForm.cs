using System;
using System.Data;
using Microsoft.Data.Sqlite;
using System.Windows.Forms;

namespace OkulOtomasyonuApp
{
    public partial class NotForm : Form
    {
        public NotForm() { InitializeComponent(); }
        private void NotForm_Load(object sender, EventArgs e) 
        { 
            ComboboxDoldur();
            Listele(); 
        }

        private void ComboboxDoldur()
        {
            try
            {
                using (SqliteConnection con = DatabaseHelper.GetConnection()) {
                    con.Open();
                    using (SqliteCommand cmd = new SqliteCommand("SELECT OgrenciID, Ad || ' ' || Soyad AS AdSoyad FROM Ogrenciler", con)) {
                        using (SqliteDataReader reader = cmd.ExecuteReader()) {
                            DataTable dt = new DataTable(); dt.Load(reader);
                            cmbOgrenci.DataSource = dt;
                            cmbOgrenci.DisplayMember = "AdSoyad";
                            cmbOgrenci.ValueMember = "OgrenciID";
                        }
                    }
                    using (SqliteCommand cmd = new SqliteCommand("SELECT DersID, DersAd FROM Dersler", con)) {
                        using (SqliteDataReader reader = cmd.ExecuteReader()) {
                            DataTable dt = new DataTable(); dt.Load(reader);
                            cmbDers.DataSource = dt;
                            cmbDers.DisplayMember = "DersAd";
                            cmbDers.ValueMember = "DersID";
                        }
                    }
                }
            }
            catch { }
        }
        
        private void Listele()
        {
            try
            {
                using (SqliteConnection con = DatabaseHelper.GetConnection()) {
                    con.Open();
                    string query = @"
                        SELECT n.NotID, n.OgrenciID, o.Ad || ' ' || o.Soyad AS Ogrenci, 
                               n.DersID, d.DersAd, n.VizeNotu, n.FinalNotu, 
                               (n.VizeNotu * 0.4 + n.FinalNotu * 0.6) AS Ortalama 
                        FROM Notlar n
                        LEFT JOIN Ogrenciler o ON n.OgrenciID = o.OgrenciID
                        LEFT JOIN Dersler d ON n.DersID = d.DersID";
                    using (SqliteCommand cmd = new SqliteCommand(query, con)) {
                        using (SqliteDataReader reader = cmd.ExecuteReader()) {
                            DataTable dt = new DataTable();
                            dt.Load(reader);
                            dataGridView1.DataSource = dt;
                            if (dataGridView1.Columns["OgrenciID"] != null) dataGridView1.Columns["OgrenciID"].Visible = false;
                            if (dataGridView1.Columns["DersID"] != null) dataGridView1.Columns["DersID"].Visible = false;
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
                    con.Open(); SqliteCommand cmd = new SqliteCommand("INSERT INTO Notlar (OgrenciID, DersID, VizeNotu, FinalNotu) VALUES (@p1, @p2, @p3, @p4)", con);
                    double vize = string.IsNullOrEmpty(txtVize.Text) ? 0 : double.Parse(txtVize.Text);
                    double final = string.IsNullOrEmpty(txtFinal.Text) ? 0 : double.Parse(txtFinal.Text);

                    cmd.Parameters.AddWithValue("@p1", cmbOgrenci.SelectedValue ?? DBNull.Value); 
                    cmd.Parameters.AddWithValue("@p2", cmbDers.SelectedValue ?? DBNull.Value);
                    cmd.Parameters.AddWithValue("@p3", vize);
                    cmd.Parameters.AddWithValue("@p4", final);
                    cmd.ExecuteNonQuery(); MessageBox.Show("Not eklendi."); Listele();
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
                    con.Open(); SqliteCommand cmd = new SqliteCommand("UPDATE Notlar SET OgrenciID=@p1, DersID=@p2, VizeNotu=@p3, FinalNotu=@p4 WHERE NotID=@id", con);
                    double vize = string.IsNullOrEmpty(txtVize.Text) ? 0 : double.Parse(txtVize.Text);
                    double final = string.IsNullOrEmpty(txtFinal.Text) ? 0 : double.Parse(txtFinal.Text);

                    cmd.Parameters.AddWithValue("@p1", cmbOgrenci.SelectedValue ?? DBNull.Value); 
                    cmd.Parameters.AddWithValue("@p2", cmbDers.SelectedValue ?? DBNull.Value);
                    cmd.Parameters.AddWithValue("@p3", vize);
                    cmd.Parameters.AddWithValue("@p4", final);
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
                    con.Open(); SqliteCommand cmd = new SqliteCommand("DELETE FROM Notlar WHERE NotID=@id", con);
                    cmd.Parameters.AddWithValue("@id", lblSeciliID.Text); cmd.ExecuteNonQuery(); MessageBox.Show("Silindi."); Listele();
                }
            }
            catch (Exception ex) { MessageBox.Show("Hata: " + ex.Message); }
        }

        private void dataGridView1_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0) {
                DataGridViewRow row = dataGridView1.Rows[e.RowIndex];
                lblSeciliID.Text = row.Cells["NotID"].Value?.ToString() ?? "";
                if (row.Cells["OgrenciID"].Value != DBNull.Value) cmbOgrenci.SelectedValue = row.Cells["OgrenciID"].Value;
                if (row.Cells["DersID"].Value != DBNull.Value) cmbDers.SelectedValue = row.Cells["DersID"].Value;
                txtVize.Text = row.Cells["VizeNotu"].Value?.ToString() ?? "";
                txtFinal.Text = row.Cells["FinalNotu"].Value?.ToString() ?? "";
            }
        }

        private void dataGridView1_DataError(object sender, DataGridViewDataErrorEventArgs e)
        {
            e.ThrowException = false;
        }
    }
}
