using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Обложувалница
{
    public partial class AddTeam : Form
    {
        public Team MyTeam { get; set; }

        public AddTeam()
        {
            InitializeComponent();
        }

        private void btAdd_Click(object sender, EventArgs e)
        {
            if (tbName.Text.Trim() != "" && tbCountry.Text.Trim() != "")
            {
                MyTeam = new Team();
                MyTeam.Name = tbName.Text;
                MyTeam.Country = tbCountry.Text;
                DialogResult= DialogResult.OK;
            }
            else
            {
                MessageBox.Show("Внесете валидни информации");
                tbName.Text = "";
                tbCountry.Text = "";
            }
        }

        private void btCancel_Click(object sender, EventArgs e)
        {
            DialogResult = DialogResult.Cancel;
        }
    }
}