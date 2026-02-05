using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Windows.Forms;

namespace Proiect2026
{
    public partial class FrmClasament : Form
    {
        public FrmClasament()
        {
            InitializeComponent();
        }

        private void FrmClasament_Load(object sender, EventArgs e)
        {
            // setari grid
            gridTopScoruri.Rows.Clear();
            gridTopScoruri.AllowUserToAddRows = false;

            // incarcare date
            incarca_date();
        }

        private void incarca_date()
        {
            string cale = Path.Combine(Application.StartupPath, "scoruri.txt");

            if (File.Exists(cale))
            {
                try
                {
                    var lista = new List<KeyValuePair<string, int>>();
                    string[] linii = File.ReadAllLines(cale);

                    foreach (string l in linii)
                    {
                        if (string.IsNullOrWhiteSpace(l)) continue;
                        string[] bucati = l.Split('|');

                        if (bucati.Length == 2)
                        {
                            int punctaj = 0;
                            int.TryParse(bucati[1], out punctaj);
                            lista.Add(new KeyValuePair<string, int>(bucati[0], punctaj));
                        }
                    }

                    // sortare lambda si top 10
                    var top10 = lista.OrderByDescending(x => x.Value).Take(10).ToList();

                    gridTopScoruri.Rows.Clear();
                    for (int i = 0; i < top10.Count; i++)
                    {
                        gridTopScoruri.Rows.Add(i + 1, top10[i].Key, top10[i].Value);
                    }
                }
                catch (Exception ex)
                {
                    MessageBox.Show("eroare la citire: " + ex.Message);
                }
            }
        }

        private void btnInapoi_Click(object sender, EventArgs e)
        {
            // inapoi la meniu
            this.Close();
        }
    }
}