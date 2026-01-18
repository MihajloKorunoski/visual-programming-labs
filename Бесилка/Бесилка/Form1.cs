using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Бесилка
{
    public partial class Form1 : Form
    {
        public RandomPicker RandomPicker { get; set; }
        public Hangman hangman { get; set; }
        private int timeLeft;

        public Form1()
        {
            InitializeComponent();
            RandomPicker = new RandomPicker();
            init();
        }

        private void updateTextBoxes()
        {
            tbWordState.Text = hangman.GetMaskedWord();
            tbGuessedLetters.Text = hangman.GetMaskedGuessedLetters();
        }

        private void btnTryLetter_Click(object sender, EventArgs e)
        {
            if (!string.IsNullOrEmpty(tbLetter.Text))
            {
                char letter = tbLetter.Text[0];
                tbLetter.Text = "";
                hangman.GuessLetter(letter);
                updateTextBoxes();
                pbWrongTries.Value = hangman.WrongCount;
                if (hangman.Win())
                {
                    timer1.Stop();
                    ShowMessageBoxForGameOver("Честитки. Победивте!! Дали сакате нова игра");
                }
                else if (hangman.Lost())
                {
                    timer1.Stop();
                    ShowMessageBoxForGameOver("Изгубивте! Дали сакате нова игра");
                }
            }
        }

        private void timer1_Tick(object sender, EventArgs e)
        {
            timeLeft -= 1;
            tbTimer.Text = $"{(timeLeft / 60)}:{(timeLeft % 60)}";
            pbTimer.Value = timeLeft;
            if (timeLeft <= 0)
            {
                ShowMessageBoxForGameOver("Времето заврши");
            }
        }

        private void init()
        {
            hangman = new Hangman(RandomPicker.pick());
            tbTimer.Text = "02:00";
            updateTextBoxes();
            pbWrongTries.Maximum = Hangman.MAX_TRIES;
            pbWrongTries.Value = 0;
            timeLeft = 120;
            timer1.Start();
            pbTimer.Maximum = 120;
            pbTimer.Value = 120;
        }
        private void ShowMessageBoxForGameOver(string description)
        {
            DialogResult dr = MessageBox.Show(description , "Game Over",
                MessageBoxButtons.YesNo);
            if (dr == DialogResult.Yes)
            {
                init();
            }
            else
            {
                this.Close();
            }
        }
    }
}