using System;
using System.Collections.Generic;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Линии
{
    public class Scene
    {
        public List<Line> Lines { get; set; }

        public Point LastPoint { get; set; }
        public float Thickness { get; set; }
        public Color Colour { get; set; }
        public int Width { get; set; }
        public int Height { get; set; }
        public bool Positioner { get; set; }
        public Point Cursor { get; set; }
        public Stack<Line> undoStack { get; set; }

        public Scene(int width, int height)
        {
            Lines = new List<Line>();
            Colour = Color.Red;
            Thickness = 1.0f;
            Width = width;
            Height = height;
            Positioner = false;
            undoStack = new Stack<Line>();
        }

        public void addClick(Point currentPoint)
        {
            if (LastPoint.IsEmpty)
            {
                LastPoint = currentPoint;
            }
            else
            {
                Lines.Add(new Line(LastPoint, currentPoint, Colour, Thickness));
                LastPoint = currentPoint;
                undoStack.Clear();
            }
        }

        public void draw(Graphics graphics)
        {
            foreach (var line in Lines)
            {
                line.draw(graphics);
            }

            if (Positioner)
            {
                Pen pen = new Pen(Color.LightGray, 1.0f);
                pen.DashStyle = DashStyle.Dot;
                graphics.DrawLine(pen, new Point(0, Cursor.Y), new Point(Width, Cursor.Y));
                graphics.DrawLine(pen, new Point(Cursor.X, 0), new Point(Cursor.X, Height));
                pen.Dispose();
            }
        }

        public void undo()
        {
            try
            {
                Line l = Lines[Lines.Count - 1];
                undoStack.Push(l);
                Lines.Remove(l);
                LastPoint = Lines[Lines.Count - 1].EndPoint;
            }
            catch (ArgumentOutOfRangeException)
            {
                MessageBox.Show("Нема линии кои можат да се избришат","Број на линии");
            }
        }

        public void redo()
        {
            if (undoStack.Count != 0)
            {
                Line l = undoStack.Pop();
                Lines.Add(l);
                LastPoint = l.EndPoint;
            }
        }
    }
}