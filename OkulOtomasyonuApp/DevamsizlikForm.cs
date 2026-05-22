using System;
using System.Data;
using Microsoft.Data.Sqlite;
using System.Windows.Forms;

namespace OkulOtomasyonuApp
{
    public partial class DevamsizlikForm : Form
    {
        public DevamsizlikForm() { InitializeComponent(); }
        private void DevamsizlikForm_Load(object sender, EventArgs e) 
        { 
            ComboboxDoldur();
            if (cmbDurum.Items.Count > 0) cmbDurum.SelectedIndex = 0;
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
                        SELECT d.DevamsizlikID, d.OgrenciID, o.Ad || ' ' || o.Soyad AS Ogrenci, 
                               d.DersID, drs.DersAd, d.Tarih, d.Durum 
                        FROM Devamsizliklar d
                        LEFT JOIN Ogrenciler o ON d.OgrenciID = o.OgrenciID
                        LEFT JOIN Dersler drs ON d.DersID = drs.DersID";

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
                    con.Open(); SqliteCommand cmd = new SqliteCommand("INSERT INTO Devamsizliklar (OgrenciID, DersID, Tarih, Durum) VALUES (@p1, @p2, @p3, @p4)", con);
                    
                    cmd.Parameters.AddWithValue("@p1", cmbOgrenci.SelectedValue ?? DBNull.Value);
                    cmd.Parameters.AddWithValue("@p2", cmbDers.SelectedValue ?? DBNull.Value);
                    cmd.Parameters.AddWithValue("@p3", dtpTarih.Value.ToString("yyyy-MM-dd"));
                    cmd.Parameters.AddWithValue("@p4", cmbDurum.SelectedItem?.ToString() ?? "");
                    cmd.ExecuteNonQuery(); MessageBox.Show("Devamsızlık eklendi."); Listele();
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
                    con.Open(); SqliteCommand cmd = new SqliteCommand("UPDATE Devamsizliklar SET OgrenciID=@p1, DersID=@p2, Tarih=@p3, Durum=@p4 WHERE DevamsizlikID=@id", con);
                    
                    cmd.Parameters.AddWithValue("@p1", cmbOgrenci.SelectedValue ?? DBNull.Value);
                    cmd.Parameters.AddWithValue("@p2", cmbDers.SelectedValue ?? DBNull.Value);
                    cmd.Parameters.AddWithValue("@p3", dtpTarih.Value.ToString("yyyy-MM-dd"));
                    cmd.Parameters.AddWithValue("@p4", cmbDurum.SelectedItem?.ToString() ?? "");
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
                    con.Open(); SqliteCommand cmd = new SqliteCommand("DELETE FROM Devamsizliklar WHERE DevamsizlikID=@id", con);
                    cmd.Parameters.AddWithValue("@id", lblSeciliID.Text); cmd.ExecuteNonQuery(); MessageBox.Show("Silindi."); Listele();
                }
            }
            catch (Exception ex) { MessageBox.Show("Hata: " + ex.Message); }
        }

        private void dataGridView1_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0) {
                DataGridViewRow row = dataGridView1.Rows[e.RowIndex];
                lblSeciliID.Text = row.Cells["DevamsizlikID"].Value?.ToString() ?? "";
                if (row.Cells["OgrenciID"].Value != DBNull.Value) cmbOgrenci.SelectedValue = row.Cells["OgrenciID"].Value;
                if (row.Cells["DersID"].Value != DBNull.Value) cmbDers.SelectedValue = row.Cells["DersID"].Value;
                
                string durum = row.Cells["Durum"].Value?.ToString() ?? "";
                if (!string.IsNullOrEmpty(durum) && cmbDurum.Items.Contains(durum)) {
                    cmbDurum.SelectedItem = durum;
                }
            }
        }
        
        private void dataGridView1_DataError(object sender, DataGridViewDataErrorEventArgs e)
        {
            e.ThrowException = false;
        }
    }
}
