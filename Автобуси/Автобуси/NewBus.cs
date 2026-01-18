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
    public partial class NewBus : Form
    {
        public Bus MyBus { get; set; }

        public NewBus()
        {
            InitializeComponent();
        }

        private void tbName_Validating(object sender, CancelEventArgs e)
        {
            if (tbName.Text.Trim().Length == 0)
            {
                errorProvider1.SetError(tbName, "Името на автобусот е задолжително");
                e.Cancel = true;
            }
            else
            {
                errorProvider1.SetError(tbName, null);
                e.Cancel = false;
            }
        }

        private void tbPlate_Validating(object sender, CancelEventArgs e)
        {
            if (tbPlate.Text.Trim().Length != 4)
            {
                errorProvider1.SetError(tbPlate, "Регистрацијата мора да има 4 цифри");
                e.Cancel = true;
            }
            else
            {
                foreach (char c in tbPlate.Text.Trim())
                {
                    if (!char.IsDigit(c))
                    {
                        errorProvider1.SetError(tbPlate, "Регистрацијата мора да има 4 цифри");
                        e.Cancel = true;
                        return;
                    }
                }

                errorProvider1.SetError(tbPlate, null);
                e.Cancel = false;
            }
        }

        private void btnSave_Click(object sender, EventArgs e)
        {
            if (ValidateChildren(ValidationConstraints.Enabled))
            {
                MyBus = new Bus(tbName.Text.Trim(), tbPlate.Text.Trim(), cbLokal.Checked);
                DialogResult = DialogResult.OK;
            }
        }

        private void btnCancel_Click(object sender, EventArgs e)
        {
            DialogResult = DialogResult.Cancel;
        }
    }
}