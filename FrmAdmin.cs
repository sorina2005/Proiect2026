using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.IO;
using System.Runtime.Serialization.Formatters.Binary;
using System.Windows.Forms;

namespace Proiect2026
{
    public partial class FrmAdmin : Form
    {
        public FrmAdmin()
        {
            InitializeComponent();
        }

        private void btnLoadTxt_Click(object sender, EventArgs e)
        {
            try
            {
                // cale fisier text
                string cale = Path.Combine(Application.StartupPath, "intrebari.txt");

                if (File.Exists(cale))
                {
                    string[] linii = File.ReadAllLines(cale);
                    dateglobale.listaintrebari.Clear();

                    foreach (string l in linii)
                    {
                        if (string.IsNullOrWhiteSpace(l)) continue;
                        string[] s = l.Split('|');
                        string[] var = s[2].Split(',');

                        // adaugare in lista
                        dateglobale.listaintrebari.Add(new intrebaregrila(s[0], int.Parse(s[1]), var, int.Parse(s[3])));
                    }

                    // refresh grid
                    gridIntrebari.DataSource = null;
                    gridIntrebari.DataSource = dateglobale.listaintrebari;

                    MessageBox.Show("date incarcate!");
                }
                else
                {
                    MessageBox.Show("fisierul nu exista!");
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("eroare: " + ex.Message);
            }
        }

        private void btnSaveBin_Click(object sender, EventArgs e)
        {
            try
            {
                // salvare binar
                using (FileStream fs = new FileStream("date.bin", FileMode.Create))
                {
#pragma warning disable SYSLIB0011
                    BinaryFormatter bf = new BinaryFormatter();
                    bf.Serialize(fs, dateglobale.listaintrebari);
#pragma warning restore SYSLIB0011
                    MessageBox.Show("date salvate binar!");
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("eroare: " + ex.Message);
            }
        }

        private void btnInapoi_Click(object sender, EventArgs e)
        {
            // inapoi la meniu
            this.Close();
        }
    }
}