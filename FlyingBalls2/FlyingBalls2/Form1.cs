using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Runtime.Serialization;
using System.Runtime.Serialization.Formatters.Binary;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace FlyingBalls2
{
    public partial class Form1 : Form
    {
        public Scene MyScene { get; set; }
        private int timerCount = 0;

        public Form1()
        {
            InitializeComponent();
            MyScene = new Scene(this.Width, this.Height);
            timer1.Interval = 100;
            timer1.Start();
            DoubleBuffered = true;
            tsslHits.Text = $"Hits: 0";
            tsslMisses.Text = $"Misses: 0";
            tsslLives.Text = $"Lives: 3";
        }

        private void Form1_Paint(object sender, PaintEventArgs e)
        {
            MyScene.draw(e.Graphics);
        }

        private void timer1_Tick(object sender, EventArgs e)
        {
            if (timerCount % 8 == 0)
            {
                MyScene.addBall();
            }

            ++timerCount;
            MyScene.move();
            updateStatusLabels();
            Invalidate();
            if (MyScene.Lives == 0)
            {
                timer1.Stop();
                if ((MessageBox.Show("Дали сакате да почнете од почеток?", "Game Over", MessageBoxButtons.YesNo) ==
                     DialogResult.Yes))
                {
                    startNewGame();
                    updateStatusLabels();
                    timer1.Start();
                }
                else
                {
                    this.Close();
                }
            }
        }

        public void startNewGame()
        {
            timerCount = 0;
            MyScene = new Scene(this.Width, this.Height);
            Invalidate();
        }

        private void Form1_MouseClick(object sender, MouseEventArgs e)
        {
            MyScene.hit(e.Location);
            updateStatusLabels();
            Invalidate();
        }

        private void updateStatusLabels()
        {
            tsslHits.Text = $"Hits: {MyScene.Hits}";
            tsslMisses.Text = $"Misses: {MyScene.Misses}";
            tsslLives.Text = $"Lives: {MyScene.Lives}";
        }

        private void Form1_Resize(object sender, EventArgs e)
        {
            MyScene.Height = this.Height;
            MyScene.Width = this.Width;
        }

        private void newToolStripMenuItem_Click(object sender, EventArgs e)
        {
            startNewGame();
        }

        private void saveToolStripMenuItem_Click(object sender, EventArgs e)
        {
            string FileName = null;
            SaveFileDialog saveFileDialog = new SaveFileDialog();
            if (saveFileDialog.ShowDialog() == DialogResult.OK)
            {
                FileName = saveFileDialog.FileName;
            }

            if (FileName != null)
            {
                using (FileStream fs = new FileStream(FileName, FileMode.OpenOrCreate))
                {
                    IFormatter formatter = new BinaryFormatter();
                    formatter.Serialize(fs, MyScene);
                }
            }
        }

        private void openToolStripMenuItem_Click(object sender, EventArgs e)
        {
            string FileName = null;
            OpenFileDialog openFileDialog = new OpenFileDialog();
            if (openFileDialog.ShowDialog() == DialogResult.OK)
            {
                FileName = openFileDialog.FileName;
                using (FileStream fs = new FileStream(FileName, FileMode.Open))
                {
                    IFormatter formatter = new BinaryFormatter();
                    MyScene = (Scene) formatter.Deserialize(fs);
                }
            }
        }
    }
}