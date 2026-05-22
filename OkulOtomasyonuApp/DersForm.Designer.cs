namespace OkulOtomasyonuApp
{
    partial class DersForm
    {
        private System.ComponentModel.IContainer components = null;
        protected override void Dispose(bool disposing) { if (disposing && (components != null)) components.Dispose(); base.Dispose(disposing); }
        private void InitializeComponent()
        {
            this.dataGridView1 = new System.Windows.Forms.DataGridView();
            this.lblBaslik = new System.Windows.Forms.Label();
            this.lblAyo = new System.Windows.Forms.Label();
            this.label1 = new System.Windows.Forms.Label(); this.label2 = new System.Windows.Forms.Label(); this.label3 = new System.Windows.Forms.Label();
            this.txtDersAd = new System.Windows.Forms.TextBox(); this.txtKredi = new System.Windows.Forms.TextBox(); this.txtOgretmenID = new System.Windows.Forms.TextBox();
            this.btnEkle = new System.Windows.Forms.Button(); this.btnGuncelle = new System.Windows.Forms.Button();
            this.btnSil = new System.Windows.Forms.Button(); this.lblSeciliID = new System.Windows.Forms.Label();
            this.btnGeri = new System.Windows.Forms.Button();
            ((System.ComponentModel.ISupportInitialize)(this.dataGridView1)).BeginInit();
            this.SuspendLayout();
            
            this.dataGridView1.AllowUserToAddRows = false; this.dataGridView1.AllowUserToDeleteRows = false;
            this.dataGridView1.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.dataGridView1.BackgroundColor = System.Drawing.Color.FromArgb(52, 73, 94);
            this.dataGridView1.Location = new System.Drawing.Point(12, 190); this.dataGridView1.Size = new System.Drawing.Size(760, 210);
            this.dataGridView1.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dataGridView1.CellClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.dataGridView1_CellClick);
            
            this.lblAyo.AutoSize = true; this.lblAyo.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Bold);
            this.lblAyo.ForeColor = System.Drawing.Color.FromArgb(241, 196, 15); this.lblAyo.Location = new System.Drawing.Point(30, 10); this.lblAyo.Text = "AYANCIK MYO";

            this.lblBaslik.AutoSize = true; this.lblBaslik.Font = new System.Drawing.Font("Segoe UI", 18F, System.Drawing.FontStyle.Bold);
            this.lblBaslik.ForeColor = System.Drawing.Color.White; this.lblBaslik.Location = new System.Drawing.Point(28, 30); this.lblBaslik.Text = "DERS İŞLEMLERİ";
            
            this.label1.AutoSize = true; this.label1.ForeColor = System.Drawing.Color.White; this.label1.Location = new System.Drawing.Point(30, 80); this.label1.Text = "Ders Adı:";
            this.label2.AutoSize = true; this.label2.ForeColor = System.Drawing.Color.White; this.label2.Location = new System.Drawing.Point(30, 110); this.label2.Text = "Kredi:";
            this.label3.AutoSize = true; this.label3.ForeColor = System.Drawing.Color.White; this.label3.Location = new System.Drawing.Point(30, 140); this.label3.Text = "Öğretmen ID:";
            
            this.txtDersAd.Location = new System.Drawing.Point(120, 77); this.txtDersAd.Size = new System.Drawing.Size(180, 23);
            this.txtKredi.Location = new System.Drawing.Point(120, 107); this.txtKredi.Size = new System.Drawing.Size(180, 23);
            this.txtOgretmenID.Location = new System.Drawing.Point(120, 137); this.txtOgretmenID.Size = new System.Drawing.Size(180, 23);
            
            this.btnEkle.BackColor = System.Drawing.Color.FromArgb(39, 174, 96); this.btnEkle.FlatStyle = System.Windows.Forms.FlatStyle.Flat; this.btnEkle.ForeColor = System.Drawing.Color.White; this.btnEkle.Location = new System.Drawing.Point(330, 75); this.btnEkle.Size = new System.Drawing.Size(120, 35); this.btnEkle.Text = "Ekle"; this.btnEkle.Click += new System.EventHandler(this.btnEkle_Click);
            this.btnGuncelle.BackColor = System.Drawing.Color.FromArgb(243, 156, 18); this.btnGuncelle.FlatStyle = System.Windows.Forms.FlatStyle.Flat; this.btnGuncelle.ForeColor = System.Drawing.Color.White; this.btnGuncelle.Location = new System.Drawing.Point(330, 120); this.btnGuncelle.Size = new System.Drawing.Size(120, 35); this.btnGuncelle.Text = "Güncelle"; this.btnGuncelle.Click += new System.EventHandler(this.btnGuncelle_Click);
            this.btnSil.BackColor = System.Drawing.Color.FromArgb(231, 76, 60); this.btnSil.FlatStyle = System.Windows.Forms.FlatStyle.Flat; this.btnSil.ForeColor = System.Drawing.Color.White; this.btnSil.Location = new System.Drawing.Point(460, 75); this.btnSil.Size = new System.Drawing.Size(120, 35); this.btnSil.Text = "Sil"; this.btnSil.Click += new System.EventHandler(this.btnSil_Click);
            
            this.btnGeri.BackColor = System.Drawing.Color.FromArgb(149, 165, 166); this.btnGeri.FlatStyle = System.Windows.Forms.FlatStyle.Flat; this.btnGeri.ForeColor = System.Drawing.Color.Black; this.btnGeri.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold); this.btnGeri.Location = new System.Drawing.Point(672, 410); this.btnGeri.Size = new System.Drawing.Size(100, 35); this.btnGeri.Text = "Geri Dön"; this.btnGeri.Click += new System.EventHandler(this.btnGeri_Click);

            this.lblSeciliID.AutoSize = true; this.lblSeciliID.Location = new System.Drawing.Point(460, 130); this.lblSeciliID.Visible = false;
            
            this.BackColor = System.Drawing.Color.FromArgb(44, 62, 80); this.ClientSize = new System.Drawing.Size(784, 461);
            this.Controls.Add(this.lblAyo); this.Controls.Add(this.lblBaslik); this.Controls.Add(this.lblSeciliID); this.Controls.Add(this.btnSil); this.Controls.Add(this.btnGuncelle); this.Controls.Add(this.btnEkle); this.Controls.Add(this.btnGeri);
            this.Controls.Add(this.txtOgretmenID); this.Controls.Add(this.txtKredi); this.Controls.Add(this.txtDersAd);
            this.Controls.Add(this.label3); this.Controls.Add(this.label2); this.Controls.Add(this.label1); this.Controls.Add(this.dataGridView1);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedDialog; this.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent; this.Text = "AYANCIK MYO - Ders İşlemleri";
            this.Load += new System.EventHandler(this.DersForm_Load);
            ((System.ComponentModel.ISupportInitialize)(this.dataGridView1)).EndInit(); this.ResumeLayout(false); this.PerformLayout();
        }
        private System.Windows.Forms.DataGridView dataGridView1;
        private System.Windows.Forms.Label lblBaslik, lblAyo, label1, label2, label3, lblSeciliID;
        private System.Windows.Forms.TextBox txtDersAd, txtKredi, txtOgretmenID;
        private System.Windows.Forms.Button btnEkle, btnGuncelle, btnSil, btnGeri;
    }
}
