using System;
using System.IO;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Kontaktformular
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void Form1_Load(object sender, EventArgs e)
        {
            string[] kontaktdaten;
            
            string speicherpfad = @"G:\Maximilian\C#\CSharp-Übungen\Kontaktformular\Kontaktformular.txt";
            if (File.Exists(speicherpfad))
            {
                kontaktdaten = File.ReadAllLines(speicherpfad);
            }
            else
            {
                return;
            }

            string anrede = kontaktdaten[0];
            if (anrede == "Frau")
            {
                rbFrau.Enabled = true;
            }
            if (anrede == "Herr")
            {
                rbHerr.Enabled = true;
            }

            tbNachname.Text     = kontaktdaten[1].ToString();
            tbVorname.Text      = kontaktdaten[2].ToString();
            tbStraße.Text       = kontaktdaten[3].ToString();
            tbHausnummer.Text   = kontaktdaten[4].ToString();
            tbPLZ.Text          = kontaktdaten[5].ToString();
            tbWohnort.Text      = kontaktdaten[6].ToString();
        }


        private void label1_Click(object sender, EventArgs e)
        {

        }

        private void label3_Click(object sender, EventArgs e)
        {

        }

        private void bAbbrechen_Click(object sender, EventArgs e)
        {
            Close();
        }

        private void gbAnrede_Enter(object sender, EventArgs e)
        {

        }

        private void groupBox2_Enter(object sender, EventArgs e)
        {

        }

        private void bSpeichern_Click(object sender, EventArgs e)
        {
            string speicherpfad = @"G:\Maximilian\C#\CSharp-Übungen\Kontaktformular\Kontaktformular.txt";
            if (!File.Exists(speicherpfad))
            {
                string anrede = "";
                if (rbFrau.Checked == true)
                {
                    anrede = "Frau";
                }
                
                if (rbHerr.Checked == true)
                {
                    anrede = "Herr";
                }

                string nachname = tbNachname.Text;
                string vorname = tbVorname.Text;
                string straße = tbStraße.Text;
                string hausnummer = tbHausnummer.Text;
                string plz = tbPLZ.Text;
                string wohnort = tbWohnort.Text;
                string[] kontaktdaten = new[] { anrede, nachname, vorname, straße, hausnummer, plz, wohnort };

                File.WriteAllLines(speicherpfad, kontaktdaten);
            }
        }

        private void bLoeschen_Click(object sender, EventArgs e)
        {
            string speicherpfad = @"G:\Maximilian\C#\CSharp-Übungen\Kontaktformular\Kontaktformular.txt";
            if (File.Exists(speicherpfad))
            {
                File.Delete(speicherpfad);
            }
        }

        private void rbHerr_CheckedChanged(object sender, EventArgs e)
        {
            
        }

        private void tbVorname_TextChanged(object sender, EventArgs e)
        {
            
        }

        private void tbStraße_TextChanged(object sender, EventArgs e)
        {

        }

        private void tbHausnummer_TextChanged(object sender, EventArgs e)
        {

        }

        private void tbPLZ_TextChanged(object sender, EventArgs e)
        {
            

        }

        private void tbWohnort_TextChanged(object sender, EventArgs e)
        {

        }

        private void tbPLZ_Leave(object sender, EventArgs e)
        {

        }

        private void tbPLZ_Validated(object sender, EventArgs e)
        {
            int plz;
            bool istZahl = int.TryParse(tbPLZ.Text, out plz);
            if (!istZahl)
            {
                MessageBox.Show("Es dürfen nur nummerische Werte eingetragen werden.", "Eingabefehler", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void tbPLZ_Validating(object sender, CancelEventArgs e)
        {

        }
    }
}
