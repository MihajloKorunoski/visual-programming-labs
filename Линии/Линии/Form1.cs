using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Линии
{
    public partial class Form1 : Form
    {
        public Scene MyScene { get; set; }

        public Form1()
        {
            MyScene = new Scene(this.Width, this.Height);
            InitializeComponent();
            thinToolStripMenuItem.Checked = true;
            positionerToolStripMenuItem.Checked = false;
            DoubleBuffered = true;
        }

        private void Form1_Paint(object sender, PaintEventArgs e)
        {
            MyScene.draw(e.Graphics);
        }

        private void Form1_MouseClick(object sender, MouseEventArgs e)
        {
            MyScene.addClick(e.Location);
            Invalidate();
            updateLinesCount();
        }

        private void thinToolStripMenuItem_Click(object sender, EventArgs e)
        {
            MyScene.Thickness = 1.0f;
            thinToolStripMenuItem.Checked = true;
            normalToolStripMenuItem.Checked = false;
            thickToolStripMenuItem.Checked = false;
        }

        private void normalToolStripMenuItem_Click(object sender, EventArgs e)
        {
            MyScene.Thickness = 2.0f;
            thinToolStripMenuItem.Checked = false;
            normalToolStripMenuItem.Checked = true;
            thickToolStripMenuItem.Checked = false;
        }

        private void thickToolStripMenuItem_Click(object sender, EventArgs e)
        {
            MyScene.Thickness = 3.0f;
            thinToolStripMenuItem.Checked = false;
            normalToolStripMenuItem.Checked = false;
            thickToolStripMenuItem.Checked = true;
        }

        private void colorToolStripMenuItem_Click(object sender, EventArgs e)
        {
            ColorDialog colorDialog = new ColorDialog();
            if (colorDialog.ShowDialog() == DialogResult.OK)
            {
                MyScene.Colour = colorDialog.Color;
            }
        }

        private void Form1_MouseMove(object sender, MouseEventArgs e)
        {
            tsslXPos.Text = $"X: {e.X}";
            tsslYPos.Text = $"Y: {e.Y}";
            MyScene.Cursor = e.Location;
            Invalidate();
        }

        private void newToolStripMenuItem_Click(object sender, EventArgs e)
        {
            MyScene = new Scene(this.Width, this.Height);
            tsslLinesCount.Text = "Lines: 0";
            tsslXPos.Text = "X: 0";
            tsslYPos.Text = "Y: 0";
            Invalidate();
        }

        private void positionerToolStripMenuItem_Click(object sender, EventArgs e)
        {
            if (MyScene.Positioner)
            {
                MyScene.Positioner = false;
                positionerToolStripMenuItem.Checked = false;
            }
            else
            {
                MyScene.Positioner = true;
                positionerToolStripMenuItem.Checked = true;
            }
        }

        private void Form1_ResizeEnd(object sender, EventArgs e)
        {
            MyScene.Width = this.Width;
            MyScene.Height = this.Height;
        }

        private void undoToolStripMenuItem_Click(object sender, EventArgs e)
        {
            MyScene.undo();
            updateLinesCount();
            Invalidate();
        }

        private void redoToolStripMenuItem_Click(object sender, EventArgs e)
        {
            MyScene.redo();
            updateLinesCount();
            Invalidate();
        }

        private void updateLinesCount()
        {
            tsslLinesCount.Text = $"Lines: {MyScene.Lines.Count}";
        }
    }
}