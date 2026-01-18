using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace TV_Store
{
    public partial class Form1 : Form
    {
        public List<Television> Televisions;

        public Form1()
        {
            Televisions = new List<Television>();
            InitializeComponent();
            lbSold.Visible = false;
            rbMostSold.Checked = true;
        }

        private void btnAddTV_Click(object sender, EventArgs e)
        {
            AddTV form = new AddTV();
            if (form.ShowDialog() == DialogResult.OK)
            {
                Televisions.Add(form.TV);
                lbTV.Items.Add(form.TV);
                calculate();
            }
        }

        private void calculate()
        {
            if (Televisions.Count > 0)
            {
                Television mostSoldTelevision = Televisions[0];
                Television tvWithHighestResolution = Televisions[0];
                foreach (Television television in Televisions)
                {
                    if (mostSoldTelevision.Sold < television.Sold)
                        mostSoldTelevision = television;
                    if (tvWithHighestResolution.Resolution < television.Resolution)
                        tvWithHighestResolution = television;
                }

                if (rbMostSold.Checked)
                {
                    rbHighestResolution.Checked = false;
                    tbRadio.Text = $"Најпродаван: {mostSoldTelevision}";
                }

                if (rbHighestResolution.Checked)
                {
                    rbMostSold.Checked = false;
                    tbRadio.Text = $"Најголема резолуција: {tvWithHighestResolution}";
                }
            }
            else
            {
                tbRadio.Text = "";
            }
        }

        private void btnDeleteTV_Click(object sender, EventArgs e)
        {
            if (MessageBox.Show("Дали сте сигурни дека сакате да го избришете телевизорот", "Избриши",
                    MessageBoxButtons.YesNo) == DialogResult.Yes)
            {
                Televisions.Remove(lbTV.SelectedItem as Television);
                lbTV.Items.RemoveAt(lbTV.SelectedIndex);
                calculate();
                lbTV.SelectedIndex = -1;
            }
        }

        private void btnSell_Click(object sender, EventArgs e)
        {
            Televisions[lbTV.SelectedIndex].Sold++;
            lbSold.Text = $"Продадени: {Televisions[lbTV.SelectedIndex].Sold}";
            calculate();
        }

        private void lbTV_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (lbTV.SelectedIndex == -1)
            {
                lbSold.Visible = false;
            }
            else
            {
                lbSold.Visible = true;
                lbSold.Text = $"Продадени: {Televisions[lbTV.SelectedIndex].Sold}";
            }
        }

        private void rbMostSold_CheckedChanged(object sender, EventArgs e)
        {
            if (Televisions.Count > 0)
            {
                calculate();
            }
        }

        private void rbHighestResolution_CheckedChanged(object sender, EventArgs e)
        {
            if (Televisions.Count > 0)
            {
                calculate();
            }
        }
    }
}