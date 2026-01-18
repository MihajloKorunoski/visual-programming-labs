using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Автобуси
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void btnAddBus_Click(object sender, EventArgs e)
        {
            NewBus bus = new NewBus();
            if (bus.ShowDialog() == DialogResult.OK)
            {
                lbBusses.Items.Add(bus.MyBus);
            }
        }

        private void lbBusses_SelectedIndexChanged(object sender, EventArgs e)
        {
            btnDeleteBus.Enabled = lbBusses.SelectedIndex != -1;
            btnAddLine.Enabled = lbBusses.SelectedIndex != -1;
            loadLines();
        }

        private void loadLines()
        {
            lbLines.Items.Clear();
            tbAverageLine.Clear();
            tbMostExpensiveLine.Clear();
            Bus bus = lbBusses.SelectedItem as Bus;
            if (bus != null && bus.Lines.Count != 0)
            {
                Line maxPrice = bus.Lines[0];
                float totalprice = 0;
                foreach (Line line in bus.Lines)
                {
                    lbLines.Items.Add(line);
                    if (line.Price > maxPrice.Price)
                    {
                        maxPrice = line;
                    }

                    totalprice += line.Price;
                }

                tbAverageLine.Text = $"{(totalprice / lbLines.Items.Count):#.0}";
                tbMostExpensiveLine.Text = maxPrice.ToString();
            }
        }

        private void btnDeleteBus_Click(object sender, EventArgs e)
        {
            if (lbBusses.SelectedIndex != -1)
            {
                if (MessageBox.Show("Дали сте сигурни дека сакате да го избришете избраниот автобус?",
                        "Избриши автобус",
                        MessageBoxButtons.YesNo) == DialogResult.Yes)
                {
                    lbBusses.Items.RemoveAt(lbBusses.SelectedIndex);
                    loadLines();
                }
            }
        }

        private void btnAddLine_Click(object sender, EventArgs e)
        {
            NewLine form = new NewLine();
            if (form.ShowDialog() == DialogResult.OK)
            {
                Bus bus = lbBusses.SelectedItem as Bus;
                bus.addDestination(form.Line);
                loadLines();
            }
        }
    }
}