using System;
using System.Windows.Forms;

namespace Proiect2026
{
    public partial class FrmMeniu : Form
    {
        public FrmMeniu()
        {
            InitializeComponent();
        }

        private void btnStart_Click(object sender, EventArgs e)
        {
            // verific daca sunt intrebari incarcate
            if (dateglobale.listaintrebari.Count == 0)
            {
                MessageBox.Show("incarca intrebari mai intai!");
                return;
            }

            FrmLogin login = new FrmLogin();
            // pornire joc doar dupa login
            if (login.ShowDialog() == DialogResult.OK)
            {
                FrmJoc joc = new FrmJoc();
                this.Hide();
                joc.ShowDialog();
                this.Show();
            }
        }

        private void btnAdmin_Click(object sender, EventArgs e)
        {
            // acces zona administrare
            FrmAdmin adm = new FrmAdmin();
            adm.ShowDialog();
        }

        private void btnClasament_Click(object sender, EventArgs e)
        {
            // afisare top scoruri
            FrmClasament clas = new FrmClasament();
            clas.ShowDialog();
        }

        private void btnIesire_Click(object sender, EventArgs e)
        {
            // inchide aplicatia
            this.Close();
        }
    }
}