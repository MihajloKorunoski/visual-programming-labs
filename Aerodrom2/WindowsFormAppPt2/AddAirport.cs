using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace WindowsFormAppPt2
{
    public partial class AddAirport : Form
    {
        public Aerodrom Airport { get; set; }
        public AddAirport()
        {
            InitializeComponent();
        }

        private void tbGrad_Validating(object sender, CancelEventArgs e)
        {
            if (tbGrad.Text.Trim() == "")
            {
                errorProvider1.SetError(tbGrad, "Името на градот е задолжително");
                e.Cancel = true;
            }
            else
            {
                errorProvider1.SetError(tbGrad, null);
                e.Cancel = false;
            }
        }

        private void tbIme_Validating(object sender, CancelEventArgs e)
        {
            if (tbIme.Text.Trim() == "")
            {
                errorProvider1.SetError(tbIme, "Името е задолжително");
                e.Cancel = true;
            }
            else
            {
                errorProvider1.SetError(tbIme, null);
                e.Cancel = false;
            }
        }

        private void tbKratenka_Validating(object sender, CancelEventArgs e)
        {
            if (tbKratenka.Text.Length != 3)
            {
                errorProvider1.SetError(tbKratenka, "Кратенката мора да има точно 3 големи букви");
                e.Cancel = true;
            }
            else
            {
                string Kratenka = tbKratenka.Text;
                if (char.IsLower(Kratenka[0])|| char.IsLower(Kratenka[1])||char.IsLower(Kratenka[2]))
                {
                    errorProvider1.SetError(tbKratenka, "Не смее да има мала буква во кратенката");
                    e.Cancel = true;
                }
                else
                {
                    errorProvider1.SetError(tbKratenka, null);
                    e.Cancel = false;
                }
            }
        }

        private void button2_Click(object sender, EventArgs e)
        {
            DialogResult = DialogResult.Cancel;
        }

        private void button1_Click(object sender, EventArgs e)
        {
            if (tbGrad.Text == "" || tbKratenka.Text.Length !=3)
            {
                MessageBox.Show("Внесете валидни податоци");
                return;
            }
            Airport = new Aerodrom(tbIme.Text,tbGrad.Text,tbKratenka.Text);
            DialogResult = DialogResult.OK;

        }
    }
}