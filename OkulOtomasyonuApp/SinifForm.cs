using System;
using System.Data;
using Microsoft.Data.Sqlite;
using System.Windows.Forms;

namespace OkulOtomasyonuApp
{
    public partial class SinifForm : Form
    {
        public SinifForm() { InitializeComponent(); }
        private void SinifForm_Load(object sender, EventArgs e) { Listele(); }
        
        private void Listele()
        {
            try
            {
                using (SqliteConnection con = DatabaseHelper.GetConnection()) {
                    con.Open();
                    using (SqliteCommand cmd = new SqliteCommand("SELECT * FROM Siniflar", con)) {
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
                    con.Open(); SqliteCommand cmd = new SqliteCommand("INSERT INTO Siniflar (SinifAd, Kapasite, RehberOgretmenID) VALUES (@p1, @p2, @p3)", con);
                    cmd.Parameters.AddWithValue("@p1", txtSinifAd.Text); 
                    
                    if (int.TryParse(txtKapasite.Text, out int kapasite)) cmd.Parameters.AddWithValue("@p2", kapasite);
                    else cmd.Parameters.AddWithValue("@p2", DBNull.Value);

                    if (int.TryParse(txtRehberOgretmenID.Text, out int rehberID)) cmd.Parameters.AddWithValue("@p3", rehberID);
                    else cmd.Parameters.AddWithValue("@p3", DBNull.Value);

                    cmd.ExecuteNonQuery(); MessageBox.Show("Sınıf eklendi."); Listele();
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
                    con.Open(); SqliteCommand cmd = new SqliteCommand("UPDATE Siniflar SET SinifAd=@p1, Kapasite=@p2, RehberOgretmenID=@p3 WHERE SinifID=@id", con);
                    cmd.Parameters.AddWithValue("@p1", txtSinifAd.Text); 
                    
                    if (int.TryParse(txtKapasite.Text, out int kapasite)) cmd.Parameters.AddWithValue("@p2", kapasite);
                    else cmd.Parameters.AddWithValue("@p2", DBNull.Value);

                    if (int.TryParse(txtRehberOgretmenID.Text, out int rehberID)) cmd.Parameters.AddWithValue("@p3", rehberID);
                    else cmd.Parameters.AddWithValue("@p3", DBNull.Value);

                    cmd.Parameters.AddWithValue("@id", lblSeciliID.Text);
                    cmd.ExecuteNonQuery(); MessageBox.Show("Sınıf güncellendi."); Listele();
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
                    con.Open(); SqliteCommand cmd = new SqliteCommand("DELETE FROM Siniflar WHERE SinifID=@id", con);
                    cmd.Parameters.AddWithValue("@id", lblSeciliID.Text); cmd.ExecuteNonQuery(); MessageBox.Show("Silindi."); Listele();
                }
            }
            catch (Exception ex) { MessageBox.Show("Hata: " + ex.Message); }
        }

        private void dataGridView1_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0) {
                DataGridViewRow row = dataGridView1.Rows[e.RowIndex];
                lblSeciliID.Text = row.Cells["SinifID"].Value.ToString();
                txtSinifAd.Text = row.Cells["SinifAd"].Value.ToString();
                txtKapasite.Text = row.Cells["Kapasite"].Value.ToString();
                txtRehberOgretmenID.Text = row.Cells["RehberOgretmenID"].Value.ToString();
            }
        }

        private void btnGeri_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}
