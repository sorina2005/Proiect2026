using System;
using System.Windows.Forms;

namespace Proiect2026
{
    public partial class FrmLogin : Form
    {
        public FrmLogin()
        {
            InitializeComponent();
        }

        private void btnOK_Click(object sender, EventArgs e)
        {
            // verific daca a scris numele
            if (string.IsNullOrWhiteSpace(txtNume.Text))
            {
                MessageBox.Show("te rog introdu un nume!");
                return;
            }

            // setez numele pentru sesiunea curenta
            dateglobale.numejucatorcurent = txtNume.Text;

            // inchid cu succes pentru a porni jocul
            this.DialogResult = DialogResult.OK;
            this.Close();
        }
    }
}