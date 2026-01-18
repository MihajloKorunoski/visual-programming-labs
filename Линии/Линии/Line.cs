using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Линии
{
    public class Line
    {
        public Point StartPoint { get; set; }
        public Point EndPoint { get; set; }
        public Color Colour { get; set; }
        public float Thickness { get; set; }

        public Line(Point startPoint, Point endPoint, Color colour, float thickness)
        {
            StartPoint = startPoint;
            EndPoint = endPoint;
            Colour = colour;
            Thickness = thickness;
        }

        public void draw(Graphics graphics)
        {
            Pen p = new Pen(Colour, Thickness);
            graphics.DrawLine(p, StartPoint, EndPoint);
            p.Dispose();
        }

        public void move(int dx, int dy)
        {
            StartPoint = new Point(StartPoint.X + dx, StartPoint.Y + dy);
            EndPoint = new Point(EndPoint.X + dx, EndPoint.Y + dy);
        }
    }
}