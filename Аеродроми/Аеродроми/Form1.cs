using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Аеродроми
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void btnAddAirport_Click(object sender, EventArgs e)
        {
            AddAirport form = new AddAirport();
            if (form.ShowDialog() == DialogResult.OK)
            {
                lbAirport.Items.Add(form.MyAirport);
            }
        }

        private void BtnDeleteAirport_Click(object sender, EventArgs e)
        {
            if (lbAirport.SelectedIndex != -1)
            {
                if (MessageBox.Show("Дали сакаате да го избришите аеродромот?","Избриши аеродром.",
                        MessageBoxButtons.YesNo) == DialogResult.Yes)
                {
                    lbAirport.Items.RemoveAt(lbAirport.SelectedIndex);
                    loadDestinations();
                }
            }
        }

        private void BtnAddDestination_Click(object sender, EventArgs e)
        {
            if (lbAirport.SelectedIndex != -1)
            {
                AddDestination addDestination = new AddDestination();
                if (addDestination.ShowDialog() == DialogResult.OK)
                {
                    Airport airport = lbAirport.SelectedItem as Airport;
                    airport.Destinations.Add(addDestination.destination);
                    loadDestinations();
                }
            }
        }

        private void loadDestinations()
        {
             lbDestinations.Items.Clear();
             tbMostExpensive.Clear();
             tbAverage.Clear();

             Airport aerodrom = lbAirport.SelectedItem as Airport;
             if (aerodrom != null && aerodrom.Destinations.Count > 0)
             {
                 Destination maxDestination = aerodrom.Destinations[0];
                 float totalDistance = 0;
                 foreach (Destination destination in aerodrom.Destinations)
                 {
                     if (checkBox1.Checked)
                     {
                         destination.Price = destination.Price - (int)(destination.Price * 0.20);
                     }
                     lbDestinations.Items.Add(destination);
                     if(destination.Price > maxDestination.Price)
                         maxDestination = destination;
                     totalDistance += destination.Distance;
                 }

                 tbMostExpensive.Text = maxDestination.ToString();
                 tbAverage.Text = (totalDistance / aerodrom.Destinations.Count).ToString(".00");
             }
        }

        private void lbAirport_SelectedIndexChanged(object sender, EventArgs e)
        {
            loadDestinations();
            BtnAddDestination.Enabled = BtnDeleteAirport.Enabled = lbAirport.SelectedIndex != -1;
        }
    }
}
