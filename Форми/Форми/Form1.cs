using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Форми
{
    public partial class Form1 : Form
    {
        public Scene MyScene { get; set; }
        public Color CurrentColour { get; set; }
        

        public enum SHAPE_TYPE
        {
            SQUARE,
            CIRCLE
        };

        public SHAPE_TYPE CurrentType;

        public Form1()
        {
            MyScene = new Scene();
            InitializeComponent();
            CurrentColour = Color.Red;
            CurrentType = SHAPE_TYPE.CIRCLE;
            DoubleBuffered = true;
        }

        private void Form1_Paint(object sender, PaintEventArgs e)
        {
            MyScene.drawAll(e.Graphics);
        }

        private void Form1_MouseClick(object sender, MouseEventArgs e)
        {
            if (!MyScene.click(e.Location))
            {
                if (CurrentType == SHAPE_TYPE.CIRCLE)
                {
                    MyScene.addShape(new Circle(e.Location, CurrentColour));
                }
                else
                {
                    MyScene.addShape(new Square(e.Location, CurrentColour));
                }
            }

            Invalidate();
        }

        private void circleToolStripMenuItem_Click(object sender, EventArgs e)
        {
            if (CurrentType == SHAPE_TYPE.SQUARE)
            {
                CurrentType = SHAPE_TYPE.CIRCLE;
            }
        }

        private void squareToolStripMenuItem_Click(object sender, EventArgs e)
        {
            if (CurrentType == SHAPE_TYPE.CIRCLE)
            {
                CurrentType = SHAPE_TYPE.SQUARE;
            }
        }

        private void startTimerToolStripMenuItem_Click(object sender, EventArgs e)
        {
            if (startTimerToolStripMenuItem.Text.Equals("Start Timer"))
            {
                timer1.Start();
                startTimerToolStripMenuItem.Text = "Stop Timer";
            }
            else
            {
                timer1.Stop();
                startTimerToolStripMenuItem.Text = "Start Timer";
            }
            Invalidate();
        }

        private void timer1_Tick(object sender, EventArgs e)
        {
            MyScene.pulse();
            Invalidate();
        }
    }
}