namespace OkulOtomasyonuApp
{
    partial class DevamsizlikForm
    {
        private System.ComponentModel.IContainer components = null;
        protected override void Dispose(bool disposing) { if (disposing && (components != null)) components.Dispose(); base.Dispose(disposing); }
        private void InitializeComponent()
        {
            this.dataGridView1 = new System.Windows.Forms.DataGridView();
            this.panelRight = new System.Windows.Forms.Panel();
            this.groupBox1 = new System.Windows.Forms.GroupBox();
            this.label1 = new System.Windows.Forms.Label(); 
            this.label2 = new System.Windows.Forms.Label(); 
            this.label3 = new System.Windows.Forms.Label(); 
            this.label4 = new System.Windows.Forms.Label();
            this.cmbOgrenci = new System.Windows.Forms.ComboBox(); 
            this.cmbDers = new System.Windows.Forms.ComboBox(); 
            this.cmbDurum = new System.Windows.Forms.ComboBox(); 
            this.dtpTarih = new System.Windows.Forms.DateTimePicker();
            this.btnEkle = new System.Windows.Forms.Button(); 
            this.btnGuncelle = new System.Windows.Forms.Button();
            this.btnSil = new System.Windows.Forms.Button(); 
            this.lblSeciliID = new System.Windows.Forms.Label();
            ((System.ComponentModel.ISupportInitialize)(this.dataGridView1)).BeginInit();
            this.panelRight.SuspendLayout();
            this.groupBox1.SuspendLayout();
            this.SuspendLayout();
            
            // dataGridView1
            this.dataGridView1.AllowUserToAddRows = false; 
            this.dataGridView1.AllowUserToDeleteRows = false;
            this.dataGridView1.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.dataGridView1.BackgroundColor = System.Drawing.Color.White;
            this.dataGridView1.Dock = System.Windows.Forms.DockStyle.Fill;
            this.dataGridView1.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dataGridView1.RowHeadersVisible = false;
            this.dataGridView1.CellClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.dataGridView1_CellClick);
            this.dataGridView1.DataError += new System.Windows.Forms.DataGridViewDataErrorEventHandler(this.dataGridView1_DataError);

            // panelRight
            this.panelRight.Dock = System.Windows.Forms.DockStyle.Right;
            this.panelRight.Width = 320;
            this.panelRight.BackColor = System.Drawing.Color.WhiteSmoke;
            this.panelRight.Controls.Add(this.groupBox1);

            this.groupBox1.Location = new System.Drawing.Point(10, 10);
            this.groupBox1.Size = new System.Drawing.Size(300, 480);
            this.groupBox1.Text = "Devamsızlık Kaydı";
            this.groupBox1.Controls.Add(this.label1); this.groupBox1.Controls.Add(this.cmbOgrenci);
            this.groupBox1.Controls.Add(this.label2); this.groupBox1.Controls.Add(this.cmbDers);
            this.groupBox1.Controls.Add(this.label3); this.groupBox1.Controls.Add(this.dtpTarih);
            this.groupBox1.Controls.Add(this.label4); this.groupBox1.Controls.Add(this.cmbDurum);
            this.groupBox1.Controls.Add(this.btnEkle); this.groupBox1.Controls.Add(this.btnGuncelle); this.groupBox1.Controls.Add(this.btnSil);
            this.groupBox1.Controls.Add(this.lblSeciliID);

            // Labels & Inputs
            this.label1.AutoSize = true; this.label1.Location = new System.Drawing.Point(20, 40); this.label1.Text = "Öğrenci:";
            this.cmbOgrenci.Location = new System.Drawing.Point(110, 37); this.cmbOgrenci.Size = new System.Drawing.Size(180, 23); this.cmbOgrenci.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            
            this.label2.AutoSize = true; this.label2.Location = new System.Drawing.Point(20, 80); this.label2.Text = "Ders:";
            this.cmbDers.Location = new System.Drawing.Point(110, 77); this.cmbDers.Size = new System.Drawing.Size(180, 23); this.cmbDers.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;

            this.label3.AutoSize = true; this.label3.Location = new System.Drawing.Point(20, 120); this.label3.Text = "Tarih:";
            this.dtpTarih.Location = new System.Drawing.Point(110, 117); this.dtpTarih.Size = new System.Drawing.Size(180, 23); this.dtpTarih.Format = System.Windows.Forms.DateTimePickerFormat.Short;

            this.label4.AutoSize = true; this.label4.Location = new System.Drawing.Point(20, 160); this.label4.Text = "Durum:";
            this.cmbDurum.Location = new System.Drawing.Point(110, 157); this.cmbDurum.Size = new System.Drawing.Size(180, 23);
            this.cmbDurum.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbDurum.Items.AddRange(new object[] { "Geçti", "Kaldı", "Raporlu", "Sorumlu" });

            this.lblSeciliID.Location = new System.Drawing.Point(20, 20); this.lblSeciliID.Visible = false;

            // Buttons
            this.btnEkle.Location = new System.Drawing.Point(100, 210); this.btnEkle.Size = new System.Drawing.Size(180, 40);
            this.btnEkle.Text = "  Kaydet"; 
            try { this.btnEkle.Image = System.Drawing.Image.FromFile("Icons\\add.png"); } catch { }
            this.btnEkle.TextImageRelation = System.Windows.Forms.TextImageRelation.ImageBeforeText;
            this.btnEkle.Click += new System.EventHandler(this.btnEkle_Click);

            this.btnGuncelle.Location = new System.Drawing.Point(100, 260); this.btnGuncelle.Size = new System.Drawing.Size(180, 40);
            this.btnGuncelle.Text = "  Güncelle"; 
            try { this.btnGuncelle.Image = System.Drawing.Image.FromFile("Icons\\update.png"); } catch { }
            this.btnGuncelle.TextImageRelation = System.Windows.Forms.TextImageRelation.ImageBeforeText;
            this.btnGuncelle.Click += new System.EventHandler(this.btnGuncelle_Click);

            this.btnSil.Location = new System.Drawing.Point(100, 310); this.btnSil.Size = new System.Drawing.Size(180, 40);
            this.btnSil.Text = "  Sil"; 
            try { this.btnSil.Image = System.Drawing.Image.FromFile("Icons\\delete.png"); } catch { }
            this.btnSil.TextImageRelation = System.Windows.Forms.TextImageRelation.ImageBeforeText;
            this.btnSil.Click += new System.EventHandler(this.btnSil_Click);

            // DevamsizlikForm
            this.ClientSize = new System.Drawing.Size(950, 520);
            this.Controls.Add(this.dataGridView1);
            this.Controls.Add(this.panelRight);
            this.Text = "Devamsızlık";
            this.Load += new System.EventHandler(this.DevamsizlikForm_Load);
            
            ((System.ComponentModel.ISupportInitialize)(this.dataGridView1)).EndInit();
            this.panelRight.ResumeLayout(false);
            this.groupBox1.ResumeLayout(false);
            this.groupBox1.PerformLayout();
            this.ResumeLayout(false);
        }

        private System.Windows.Forms.DataGridView dataGridView1;
        private System.Windows.Forms.Panel panelRight;
        private System.Windows.Forms.GroupBox groupBox1;
        private System.Windows.Forms.Label label1, label2, label3, label4, lblSeciliID;
        private System.Windows.Forms.ComboBox cmbOgrenci, cmbDers, cmbDurum;
        private System.Windows.Forms.DateTimePicker dtpTarih;
        private System.Windows.Forms.Button btnEkle, btnGuncelle, btnSil;
    }
}
