using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Security.Cryptography;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace WindowsFormAppPt2
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void btnAddAirport_Click(object sender, EventArgs e)
        {
            AddAirport addAirport = new AddAirport();
            if (addAirport.ShowDialog() == DialogResult.OK)
            {
                lbAerodromi.Items.Add(addAirport.Airport);
                btnAddDestination.Enabled = lbAerodromi.SelectedIndex != -1;
                btnDeleteAirport.Enabled = lbAerodromi.SelectedIndex != -1;
            }
        }

        private void btnDeleteAirport_Click(object sender, EventArgs e)
        {
            if (lbAerodromi.SelectedIndex != -1)
            {
                if (MessageBox.Show("Дали сакате да го избришите Аеродромот",
                    "Избриши Аеродром",
                    MessageBoxButtons.YesNo) == DialogResult.Yes)
                {
                    lbAerodromi.Items.RemoveAt(lbAerodromi.SelectedIndex);
                    loadDestinations();
                }
                else
                {
                    lbAerodromi.SelectedItems.Clear();
                    return;
                }
            }
        }

        private void btnAddDestination_Click(object sender, EventArgs e)
        {
            if (lbAerodromi.SelectedIndex != -1)
            {
                AddDestination addDestination = new AddDestination();
                if (addDestination.ShowDialog() == DialogResult.OK)
                {
                    Aerodrom aerodrom = lbAerodromi.SelectedItem as Aerodrom;
                    aerodrom.Destinations.Add(addDestination.MyDestination);
                    loadDestinations();
                }
            }
        }

        private void loadDestinations()
        {
            lbDestinacii.Items.Clear();
            tbNajskapaDestinacija.Clear();
            tbProsechnaDolzhina.Clear();

            Aerodrom aerodrom = lbAerodromi.SelectedItem as Aerodrom;
            if (aerodrom != null && aerodrom.Destinations.Count > 0)
            {
                Destination maxDestination = aerodrom.Destinations[0];
                float totalDistance = 0;
                foreach (var destination in aerodrom.Destinations)
                {
                    if (checkBox1.Checked)
                    {
                        destination.Price -= (int) (destination.Price * 0.2);
                    }
                    lbDestinacii.Items.Add(destination);
                    if (destination.Price > maxDestination.Price)
                    {
                        maxDestination = destination;
                    }

                    totalDistance += destination.Distance;
                }

                tbNajskapaDestinacija.Text = maxDestination.ToString();
                tbProsechnaDolzhina.Text = (totalDistance / aerodrom.Destinations.Count).ToString(".00");
            }
        }

        private void lbAerodromi_SelectedIndexChanged(object sender, EventArgs e)
        {
            loadDestinations();
        }
    }
}