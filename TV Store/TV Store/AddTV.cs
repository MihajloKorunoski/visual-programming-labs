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
    public partial class AddTV : Form
    {
        public Television TV { get; set; }

        public AddTV()
        {
            InitializeComponent();

        }

        private void tbSeller_Validating(object sender, CancelEventArgs e)
        {
            if (tbSeller.Text.Trim().Length == 0)
            {
                errorProvider1.SetError(tbSeller,"Името на производителот е задолжително");
                e.Cancel = true;
            }
            else
            {
                errorProvider1.SetError(tbSeller,null);
                e.Cancel = false;
            }
        }

        private void btnAdd_Click(object sender, EventArgs e)
        {
            if (ValidateChildren(ValidationConstraints.Enabled))
            {
                TV = new Television(tbSeller.Text, (int)nudResolution.Value);
                DialogResult = DialogResult.OK;
            }
        }

        private void btnCancel_Click(object sender, EventArgs e)
        {
            DialogResult = DialogResult.Cancel;
        }

        private void nudResolution_Validating(object sender, CancelEventArgs e)
        {
            if (nudResolution.Value < 50)
            {
                errorProvider1.SetError(nudResolution, "Името на производителот е задолжително");
                e.Cancel = true;
            }
            else
            {
                errorProvider1.SetError(nudResolution, null);
                e.Cancel = false;
            }
        }
    }
}
