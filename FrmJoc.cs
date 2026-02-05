using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.IO;
using System.Windows.Forms;

namespace Proiect2026
{
    public partial class FrmJoc : Form
    {
        int indexcurent = 0;
        int scorjucator = 0;
        List<intrebare> intrebariActive;

        public FrmJoc()
        {
            InitializeComponent();

            // amestecare intrebari din lista globala
            intrebariActive = dateglobale.listaintrebari.OrderBy(x => Guid.NewGuid()).ToList();

            // setari bara de progres
            if (intrebariActive.Count > 0)
            {
                pbProgress.Minimum = 0;
                pbProgress.Maximum = intrebariActive.Count;
                pbProgress.Value = 0;
            }

            incarca_intrebare();
        }

        void incarca_intrebare()
        {
            if (indexcurent < intrebariActive.Count)
            {
                var q = (intrebaregrila)intrebariActive[indexcurent];
                lblEnuntIntrebare.Text = q.textintrebare;
                btn1.Text = q.variante[0];
                btn2.Text = q.variante[1];
                btn3.Text = q.variante[2];
                btn4.Text = q.variante[3];

                lblScor.Text = "scor curent: " + scorjucator;
                lblStatus.Text = "intrebarea: " + (indexcurent + 1) + " / " + intrebariActive.Count;
            }
            else
            {
                final_joc();
            }
        }

        private void btnRaspuns_Click(object sender, EventArgs e)
        {
            try
            {
                Button btn = (Button)sender;
                int variantaAlesa = int.Parse(btn.Tag.ToString());

                // verificare raspuns
                if (intrebariActive[indexcurent].verificarespuns(variantaAlesa))
                {
                    scorjucator += 10;
                    MessageBox.Show("corect!");
                }
                else
                {
                    MessageBox.Show("gresit!");
                }

                indexcurent++;

                // update vizual bara
                pbProgress.Value = indexcurent;
                pbProgress.Update();

                if (indexcurent == intrebariActive.Count)
                {
                    Application.DoEvents();
                }

                incarca_intrebare();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }

        void final_joc()
        {
            try
            {
                string cale = Path.Combine(Application.StartupPath, "scoruri.txt");

                // format salvare: nume|scor
                string dateDeSalvat = dateglobale.numejucatorcurent + "|" + scorjucator.ToString() + Environment.NewLine;

                // adaug la finalul fisierului existent
                File.AppendAllText(cale, dateDeSalvat);

                MessageBox.Show("scorul tau a fost adaugat in istoric!");
            }
            catch (Exception ex)
            {
                MessageBox.Show("eroare la salvare: " + ex.Message);
            }

            this.Close();
        }
    }
}