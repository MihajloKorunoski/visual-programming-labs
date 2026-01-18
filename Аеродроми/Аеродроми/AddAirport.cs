using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Text.RegularExpressions;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Аеродроми
{
    public partial class AddAirport : Form
    {
        public Airport MyAirport { get; set; }
        public AddAirport()
        {
            InitializeComponent();
        }

        private void tbCity_Validating(object sender, CancelEventArgs e)
        {
            if (tbCity.Text.Trim().Length == 0)
            {
                errorProvider1.SetError(tbCity,"Градот задолжително мора да се внеси!");
                e.Cancel = true;
            }
            else
            {
                errorProvider1.SetError(tbCity,null);
                e.Cancel = false;
            }
            
        }

        private void tbName_Validating(object sender, CancelEventArgs e)
        {
            if (tbName.Text.Trim().Length == 0)
            {
                errorProvider1.SetError(tbName, "Името задолжително мора да се внеси!");
                e.Cancel = true;
            }
            else
            {
                errorProvider1.SetError(tbName, null);
                e.Cancel = false;
            }
        }

        private void tbShortcut_Validating(object sender, CancelEventArgs e)
        {
            if (tbShortcut.Text.Trim().Length != 3)
            {
                errorProvider1.SetError(tbShortcut, "Кратенката треба да има точно три големи букви!");
                e.Cancel = true;
            }
            else
            {
                // bool result = Char.IsLower(shortcut, 0) || Char.IsLower(shortcut, 1) || Char.IsLower(shortcut, 2);
                if (tbShortcut.Text.ToUpper() != tbShortcut.Text)
                {
                    errorProvider1.SetError(tbShortcut, "Кратенката треба да има точно три големи букви!");
                    e.Cancel = true;
                }
                else
                {
                    errorProvider1.SetError(tbShortcut, null);
                    e.Cancel = false;
                }
            }
        }

        private void btnCancel_Click(object sender, EventArgs e)
        {
            DialogResult = DialogResult.Cancel;
        }

        private void btnAdd_Click(object sender, EventArgs e)
        {
            if (ValidateChildren(ValidationConstraints.Enabled))
            {
                MyAirport = new Airport(tbCity.Text, tbName.Text, tbShortcut.Text);
                DialogResult = DialogResult.OK;
            }
        }
    }
}
