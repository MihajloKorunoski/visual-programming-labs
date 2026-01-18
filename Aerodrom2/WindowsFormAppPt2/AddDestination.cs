using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace WindowsFormAppPt2
{
    public partial class AddDestination : Form
    {
        public Destination MyDestination { get; set; }
        public AddDestination()
        {
            InitializeComponent();
        }

        private void btnCancel_Click(object sender, EventArgs e)
        {
            DialogResult = DialogResult.Cancel;
        }

        private void btnAdd_Click(object sender, EventArgs e)
        {
            MyDestination = new Destination(tbIme.Text,(int)nudCena.Value,(int)nudDolzhina.Value);
            DialogResult = DialogResult.OK;
        }
    }
}
