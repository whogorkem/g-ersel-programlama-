using System;
using System.Windows.Forms;

namespace OkulOtomasyonuApp
{
    public partial class SifreForm : Form
    {
        public SifreForm() { InitializeComponent(); }

        private void btnGiris_Click(object sender, EventArgs e)
        {
            if (txtSifre.Text == "5541") {
                this.DialogResult = DialogResult.OK;
                this.Close();
            } else {
                MessageBox.Show("Hatalı Şifre!", "Güvenlik Uyarısı", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtSifre.Clear();
            }
        }

        private void txtSifre_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter) {
                btnGiris_Click(sender, e);
                e.Handled = true;
                e.SuppressKeyPress = true;
            }
        }
    }
}
