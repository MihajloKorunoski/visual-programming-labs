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
    public partial class NovaMarka : Form
    {
        public Brand MyBrand;

        public NovaMarka()
        {
            MyBrand = new Brand();
            InitializeComponent();
        }


        private void btnCancel_Click(object sender, EventArgs e)
        {
            DialogResult = DialogResult.Cancel;
            Close();
        }


        private void tbName_Validating(object sender, CancelEventArgs e)
        {
            if (tbName.Text.Trim().Length == 0)
            {
                errorProvider1.SetError(tbName, "Името е задолжително");
                e.Cancel = true;
            }
            else
            {
                errorProvider1.SetError(tbName, null);
                e.Cancel = false;
            }
        }

        private void tbCode_Validating(object sender, CancelEventArgs e)
        {
            if (tbCode.Text.Trim().Length == 0)
            {
                errorProvider1.SetError(tbCode, "Шифрата е задолжителна");
                e.Cancel = true;
            }
            else
            {
                errorProvider1.SetError(tbCode, null);
                e.Cancel = false;
            }
        }

        private void btnAdd_Click(object sender, EventArgs e)
        {
            if (ValidateChildren(ValidationConstraints.Enabled))
            {
                MyBrand.Name = tbName.Text;
                MyBrand.Code = tbCode.Text;
                DialogResult = DialogResult.OK;
                Close();
            }
        }
    }
}