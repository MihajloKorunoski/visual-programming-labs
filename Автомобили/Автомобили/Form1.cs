using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Автомобили
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void btnAddBrand_Click(object sender, EventArgs e)
        {
            NovaMarka novaMarka = new NovaMarka();
            if (novaMarka.ShowDialog() == DialogResult.OK)
            {
                lbBrands.Items.Add(novaMarka.MyBrand);
                addBrands();
            }
        }

        private void addBrands()
        {
            cbBrand.Items.Clear();
            for (int i = 0; i < lbBrands.Items.Count; i++)
            {
                Brand brand = (Brand) lbBrands.Items[i];
                cbBrand.Items.Add(brand);
            }
        }

        private void btnAddCar_Click(object sender, EventArgs e)
        {
            if (cbBrand.SelectedIndex == -1)
            {
                MessageBox.Show("Изберете Марка", "Error");
                return;
            }

            if (tbModel.Text.Trim().Length == 0)
            {
                MessageBox.Show("Внесете модел!", "Error");
                return;
            }

            Automobile automobile = new Automobile();
            automobile.MyBrand = cbBrand.SelectedItem as Brand;
            automobile.Model = tbModel.Text;
            automobile.Consumption = (double) nudConsumption.Value;
            automobile.Price = (int) nudPrice.Value;
            lbCars.Items.Add(automobile);
            cbBrand.SelectedIndex = -1;
            tbModel.Clear();
            nudPrice.Value = 1;
            nudConsumption.Value = 0.0M;
            calculate();
        }

        private void calculate()
        {
            if (lbCars.Items.Count > 0)
            {
                Automobile mostEconomic = lbCars.Items[0] as Automobile;
                Automobile mostExpensive = lbCars.Items[0] as Automobile;
                double sum = mostEconomic.Consumption;
                for (int i = 1; i < lbCars.Items.Count; ++i)
                {
                    Automobile a = lbCars.Items[i] as Automobile;
                    if (mostExpensive.Price < a.Price)
                    {
                        mostExpensive = a;
                    }

                    if (mostEconomic.Consumption > a.Consumption)
                    {
                        mostEconomic = a;
                    }

                    sum += a.Consumption;
                }

                tbAverageConsumption.Text = $"{(sum / lbCars.Items.Count):0.0}";
                tbMostEconomic.Text = mostEconomic.ToString();
                tbMostExpensive.Text = mostExpensive.ToString();
            }
            else
            {
                tbAverageConsumption.Clear();
                tbMostEconomic.Clear();
                tbMostExpensive.Clear();
            }
        }

        private void btnDeleteCar_Click(object sender, EventArgs e)
        {
            if (lbCars.SelectedIndex != -1)
            {
                if (MessageBox.Show("Дали сте сигурни дека сакате да го избришете избраниот автомобил?",
                        "Потврда за бришење", MessageBoxButtons.YesNo) == DialogResult.Yes)
                {
                    lbCars.Items.RemoveAt(lbCars.SelectedIndex);
                    calculate();
                }
            }
        }
    }
}