namespace OkulOtomasyonuApp
{
    partial class MainForm
    {
        private System.ComponentModel.IContainer components = null;
        protected override void Dispose(bool disposing) { if (disposing && (components != null)) components.Dispose(); base.Dispose(disposing); }

        private void InitializeComponent()
        {
            this.toolStrip1 = new System.Windows.Forms.ToolStrip();
            this.btnOgrenci = new System.Windows.Forms.ToolStripButton();
            this.btnOgretmen = new System.Windows.Forms.ToolStripButton();
            this.btnSinavlar = new System.Windows.Forms.ToolStripButton();
            this.btnNotlar = new System.Windows.Forms.ToolStripButton();
            this.btnDevamsizlik = new System.Windows.Forms.ToolStripButton();
            this.btnDisiplin = new System.Windows.Forms.ToolStripButton();
            this.toolStripSeparator1 = new System.Windows.Forms.ToolStripSeparator();
            this.btnCikis = new System.Windows.Forms.ToolStripButton();
            this.toolStrip1.SuspendLayout();
            this.SuspendLayout();
            


            // Butonlar
            this.btnOgrenci = new System.Windows.Forms.ToolStripButton();
            ConfigureButton(this.btnOgrenci, "Öğrenciler", "Icons\\student.png");
            this.btnOgrenci.Click += new System.EventHandler(this.btnOgrenci_Click);

            this.btnOgretmen = new System.Windows.Forms.ToolStripButton();
            ConfigureButton(this.btnOgretmen, "Öğretmenler", "Icons\\teacher.png");
            this.btnOgretmen.Click += new System.EventHandler(this.btnOgretmen_Click);

            this.btnDersler = new System.Windows.Forms.ToolStripButton();
            ConfigureButton(this.btnDersler, "Dersler", "Icons\\book.png");
            this.btnDersler.Click += new System.EventHandler(this.btnDersler_Click);

            this.btnSinavlar = new System.Windows.Forms.ToolStripButton();
            ConfigureButton(this.btnSinavlar, "Sınavlar", "Icons\\exam.png");
            this.btnSinavlar.Click += new System.EventHandler(this.btnSinavlar_Click);

            this.btnSiniflar = new System.Windows.Forms.ToolStripButton();
            ConfigureButton(this.btnSiniflar, "Sınıflar", "Icons\\book.png");
            this.btnSiniflar.Click += new System.EventHandler(this.btnSiniflar_Click);

            this.btnNotlar = new System.Windows.Forms.ToolStripButton();
            ConfigureButton(this.btnNotlar, "Ders Notları", "Icons\\book.png");
            this.btnNotlar.Click += new System.EventHandler(this.btnNotlar_Click);

            this.btnDevamsizlik = new System.Windows.Forms.ToolStripButton();
            ConfigureButton(this.btnDevamsizlik, "Devamsızlık", "Icons\\calendar.png");
            this.btnDevamsizlik.Click += new System.EventHandler(this.btnDevamsizlik_Click);

            this.btnDisiplin = new System.Windows.Forms.ToolStripButton();
            ConfigureButton(this.btnDisiplin, "Disiplin", "Icons\\scales.png");
            this.btnDisiplin.Click += new System.EventHandler(this.btnDisiplin_Click);

            this.toolStripSeparator1 = new System.Windows.Forms.ToolStripSeparator();
            this.toolStripSeparator1.Size = new System.Drawing.Size(6, 67);

            this.btnCikis = new System.Windows.Forms.ToolStripButton();
            ConfigureButton(this.btnCikis, "Çıkış", "Icons\\exit.png");
            this.btnCikis.Click += new System.EventHandler(this.btnCikis_Click);

            // toolStrip1
            this.toolStrip1.BackColor = System.Drawing.Color.FromArgb(236, 240, 241);
            this.toolStrip1.ImageScalingSize = new System.Drawing.Size(48, 48);
            this.toolStrip1.GripStyle = System.Windows.Forms.ToolStripGripStyle.Hidden;
            this.toolStrip1.Items.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.btnOgrenci,
            this.btnOgretmen,
            this.btnDersler,
            this.btnSiniflar,
            this.btnSinavlar,
            this.btnNotlar,
            this.btnDevamsizlik,
            this.btnDisiplin,
            this.toolStripSeparator1,
            this.btnCikis});
            this.toolStrip1.Location = new System.Drawing.Point(0, 0);
            this.toolStrip1.Name = "toolStrip1";
            this.toolStrip1.Padding = new System.Windows.Forms.Padding(10, 5, 10, 5);
            this.toolStrip1.Size = new System.Drawing.Size(1008, 80);
            this.toolStrip1.TabIndex = 0;
            this.toolStrip1.Text = "toolStrip1";
            this.toolStrip1.Dock = System.Windows.Forms.DockStyle.Top;

            // MainForm
            this.ClientSize = new System.Drawing.Size(1008, 681);
            this.Controls.Add(this.toolStrip1);
            this.IsMdiContainer = true;
            this.BackColor = System.Drawing.Color.FromArgb(240, 240, 240);
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.WindowState = System.Windows.Forms.FormWindowState.Maximized;
            this.Text = "AYANCIK MYO - Ana Ekran";
            
            this.toolStrip1.ResumeLayout(false);
            this.toolStrip1.PerformLayout();
            this.ResumeLayout(false);
            this.PerformLayout();
        }

        private void ConfigureButton(System.Windows.Forms.ToolStripButton btn, string text, string iconPath)
        {
            btn.ImageTransparentColor = System.Drawing.Color.Magenta;
            btn.Name = "btn" + text.Replace(" ", "");
            btn.Size = new System.Drawing.Size(80, 67);
            btn.Text = text;
            btn.TextImageRelation = System.Windows.Forms.TextImageRelation.ImageAboveText;
            btn.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            btn.Margin = new System.Windows.Forms.Padding(5, 1, 5, 2);
            try {
                string appPath = System.IO.Path.GetDirectoryName(System.Reflection.Assembly.GetExecutingAssembly().Location);
                btn.Image = System.Drawing.Image.FromFile(System.IO.Path.Combine(appPath, iconPath));
            } catch { } // İkon bulunamazsa hata vermesin
        }
        private System.Windows.Forms.ToolStrip toolStrip1;
        private System.Windows.Forms.ToolStripButton btnOgrenci, btnOgretmen, btnDersler, btnSiniflar, btnSinavlar, btnNotlar, btnDevamsizlik, btnDisiplin, btnCikis;
        private System.Windows.Forms.ToolStripSeparator toolStripSeparator1;
    }
}
