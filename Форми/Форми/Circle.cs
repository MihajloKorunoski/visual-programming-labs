using System;
using System.CodeDom;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Форми
{
    public class Circle : Shape
    {
        public int Radius = 25;
        public Circle(Point location, Color colour) : base(location, colour)
        {
        }

        public override void draw(Graphics g)
        {
            Brush b = new SolidBrush(this.Colour);
            g.FillEllipse(b, Location.X - Radius, Location.Y - Radius, 2 * Radius, 2 * Radius);
            b.Dispose();
            if (isSelected)
            {
                Pen p = new Pen(Color.Yellow, 3);
                g.DrawEllipse(p, Location.X - Radius, Location.Y - Radius, 2 * Radius, 2 * Radius);
                p.Dispose();
            }
            
        }

        public override bool isClicked(Point p)
        {
            //sqrt((x1-x2)^2 + (y1-y2)^2) < radius / ()²
            // (x1 - x2) ^ 2 + (y1 - y2) ^ 2 < radius*radius
            return ((Location.X - p.X) * (Location.X - p.X) + (Location.Y - p.Y) * (Location.Y - p.Y)) < Radius * Radius;
        }

        public override void pulse()
        {
            if (increase)
            {
                Radius += 2;
                if (Radius > 60)
                    increase = false;
            }
            else
            {
                Radius -= 2;
                if (Radius <= 25)
                {
                    increase = true;
                }
            }
        }
    }
}