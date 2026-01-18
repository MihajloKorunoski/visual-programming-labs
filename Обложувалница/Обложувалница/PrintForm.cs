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
    public partial class PrintForm : Form
    {
        public List<Ticket> Tickets { get; set; }
        public string dobivka { get; set; }
        public string danok { get; set; }
        public string uplata { get; set; }
        public string koeficient { get; set; }

        public PrintForm()
        {
            InitializeComponent();
        }

        public void init()
        {
            lbCoef.Text = koeficient;
            lbUplata.Text = uplata;
            lbDobivka.Text = dobivka;
            lbDanok.Text = danok;
            foreach (var ticket in Tickets)
            {
                DataGridViewRow row = (DataGridViewRow) dataTickets.Rows[0].Clone();
                row.Cells[0].Value = ticket.game.Code;
                row.Cells[1].Value = ticket;
                row.Cells[2].Value = ticket.game.coeficients[ticket.type];
                dataTickets.Rows.Add(row);

            }
        }
    }

}
