using System;
using System.Drawing;
using System.Windows.Forms;

namespace OkulOtomasyonuApp
{
    public partial class MainForm : Form
    {
        public MainForm() 
        { 
            InitializeComponent(); 
            this.IsMdiContainer = true;
        }

        private void CloseAllMdiChildren()
        {
            foreach (Form frm in this.MdiChildren)
            {
                frm.Close();
            }
        }

        private void ShowFormCentered(Form frm)
        {
            CloseAllMdiChildren();
            frm.MdiParent = this;
            frm.StartPosition = FormStartPosition.Manual;
            frm.Show();
            
            // ToolStrip ve pencere kenarlıklarını hesaba katarak tam ortaya hizalama
            int x = (this.ClientSize.Width - frm.Width) / 2;
            int y = (this.ClientSize.Height - this.toolStrip1.Height - frm.Height) / 2;
            
            if (x < 0) x = 0;
            if (y < 0) y = 0;
            
            frm.Location = new Point(x, y);
        }

        private void btnOgrenci_Click(object sender, EventArgs e) 
        { 
            using (SifreForm sf = new SifreForm()) {
                if (sf.ShowDialog() == DialogResult.OK) { 
                    ShowFormCentered(new OgrenciForm());
                }
            }
        }

        private void btnOgretmen_Click(object sender, EventArgs e) 
        { 
            using (SifreForm sf = new SifreForm()) {
                if (sf.ShowDialog() == DialogResult.OK) { 
                    ShowFormCentered(new OgretmenForm());
                }
            }
        }

        private void btnDersler_Click(object sender, EventArgs e) 
        { 
            ShowFormCentered(new DersForm());
        }

        private void btnSinavlar_Click(object sender, EventArgs e) 
        { 
            ShowFormCentered(new SinavForm());
        }

        private void btnSiniflar_Click(object sender, EventArgs e) 
        { 
            ShowFormCentered(new SinifForm());
        }

        private void btnNotlar_Click(object sender, EventArgs e) 
        { 
            ShowFormCentered(new NotForm());
        }

        private void btnDevamsizlik_Click(object sender, EventArgs e) 
        { 
            using (SifreForm sf = new SifreForm()) {
                if (sf.ShowDialog() == DialogResult.OK) { 
                    ShowFormCentered(new DevamsizlikForm());
                }
            }
        }

        private void btnDisiplin_Click(object sender, EventArgs e) 
        { 
            using (SifreForm sf = new SifreForm()) {
                if (sf.ShowDialog() == DialogResult.OK) { 
                    ShowFormCentered(new DisiplinForm());
                }
            }
        }

        private void btnCikis_Click(object sender, EventArgs e) 
        { 
            Application.Exit(); 
        }
    }
}
