using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Runtime.InteropServices.ComTypes;
using System.Text;
using System.Threading.Tasks;

namespace Цртање_Полигони
{
    [Serializable]
    public class Polygon
    {
        public List<Point> Points { get; set; }
        public bool IsCompleted { get; set; }
        public bool nearStart { get; set; }
        public Color Colour { get; set; }

        public Polygon()
        {
            Points = new List<Point>();
            IsCompleted = false;
            Colour = Color.Goldenrod;
            nearStart = false;
        }

        public void addPoint(Point p)
        {
            Points.Add(p);
            if (nearStart)
            {
                IsCompleted = true;
            }
        }

        public void draw(Graphics graphics)
        {
            if (IsCompleted)
            {
                Brush brush = new SolidBrush(Colour);
                graphics.FillPolygon(brush, Points.ToArray());
                brush.Dispose();
            }

            Pen pen = new Pen(Color.Black);
            if (Points.Count > 1)
            {
                graphics.DrawLines(pen, Points.ToArray());
                /*            for (int i = 1; i < Points.Count; ++i)
                            {
                                graphics.DrawLine(pen, Points[i - 1], Points[i]);
                            }
                */
                Point start = Points[0];
                if (nearStart)
                {
                    graphics.DrawEllipse(pen, start.X - 5, start.Y - 5, 10, 10);
                }
            }


            pen.Dispose();
        }

        public void checkIfNearStart(Point point)
        {
            Point start = Points[0];
            double distance = Math.Sqrt(Math.Pow(start.X - point.X, 2) + Math.Pow(start.Y - point.Y, 2));
            if (distance < 5)
            {
                nearStart = true;
            }
            else
            {
                nearStart = false;
            }
        }

        public bool isEmpty()
        {
            return Points.Count == 0;
        }

        public Point getLastPoint()
        {
            return Points[Points.Count - 1];
        }
    }
}