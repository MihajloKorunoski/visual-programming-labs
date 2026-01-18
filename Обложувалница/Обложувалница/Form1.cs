using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Windows.Forms.Design;

namespace Обложувалница
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void btnAddTeam_Click(object sender, EventArgs e)
        {
            AddTeam addTeam = new AddTeam();
            DialogResult result = addTeam.ShowDialog();
            if (result == DialogResult.OK)
            {
                lbTeams.Items.Add(addTeam.MyTeam);
            }
        }

        private void btnAddBilten_Click(object sender, EventArgs e)
        {
            if (lbTeams.SelectedItems.Count != 2 )
            {
                MessageBox.Show("Изберете точно два тима");
            }
            else
            {
                if (Shifra.Text != "")
                {
                    Game game = new Game();
                    game.Home = (Team)lbTeams.SelectedItems[0];
                    game.Away = (Team)lbTeams.SelectedItems[1];
                    game.coeficients[0] = nud1.Value;
                    game.coeficients[1] = nud1.Value;
                    game.coeficients[2] = nud1.Value;
                    game.Code = Shifra.Text;
                    lbGames.Items.Add(game);
                    lbTeams.SelectedItems.Clear();
                    Shifra.Text = "";
                }
                else
                {
                    MessageBox.Show("Мора да внесете шифра");
                }
            }
        }

        private void btnAddGame_Click(object sender, EventArgs e)
        {
            if (cbTip.SelectedIndex == -1)
            {
                MessageBox.Show("Внесете валиден тип");
                return;
            }

            if (tbShifra.Text.Trim() != "")
            {
                Game temp = null;
                foreach (Game game in lbGames.Items)
                {
                    if (game.Code == tbShifra.Text)
                    {
                        temp = game;
                    }
                }

                if (temp == null)
                {
                    MessageBox.Show("Натпревар со внесената шифра не постои во листата");
                    return;
                }

                Ticket ticket = new Ticket();
                ticket.game = temp;
                ticket.type = cbTip.SelectedIndex;
                lbTiket.Items.Add(ticket);
                tbShifra.Text = "";
            }
            else if (lbGames.SelectedIndex != -1)
            {
                Ticket ticket = new Ticket();
                ticket.game = (Game) lbGames.SelectedItem;
                ticket.type = cbTip.SelectedIndex;
                lbTiket.Items.Add(ticket);
                lbGames.SelectedItems.Clear();
            }
            else
            {
                MessageBox.Show("Внесете шифра или изберете натпревар од листата!");
                return;
            }

            recalculateCoefficients();
        }

        private void recalculateCoefficients()
        {
            decimal totalCoefficient = 1;
            foreach (Ticket ticket in lbTiket.Items)
            {
                Game game = ticket.game;
                totalCoefficient *= game.coeficients[ticket.type];

            }

            tbCoef.Text = totalCoefficient.ToString(".00");
            tbDobivka.Text = (totalCoefficient * nudUplata.Value).ToString(".00");
        }

        private void nudUplata_ValueChanged(object sender, EventArgs e)
        {
            recalculateCoefficients();
        }

        private void btnPrint_Click(object sender, EventArgs e)
        {
            PrintForm print = new PrintForm();
            List<Ticket> tickets = new List<Ticket>();
            foreach (Ticket ticket in lbTiket.Items)
            {
                tickets.Add(ticket);
            }

            print.Tickets = tickets;
            print.dobivka = tbDobivka.Text;
            print.koeficient = tbCoef.Text;
            print.uplata = nudUplata.Value.ToString();
            print.danok = (decimal.Parse(tbDobivka.Text) * 0.10m).ToString(".00");
            print.init();

            print.ShowDialog();
        }
    }
}
