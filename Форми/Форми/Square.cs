using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Форми
{
    public class Square : Shape
    {
        public int size = 50;

        public Square(Point location, Color colour) : base(location, colour)
        {
        }

        public override void draw(Graphics g)
        {
            Brush b = new SolidBrush(this.Colour);
            g.FillRectangle(b, Location.X - size / 2, Location.Y - size / 2, size, size);
            b.Dispose();
            if (isSelected)
            {
                Pen p = new Pen(Color.Yellow, 3);
                g.DrawRectangle(p, Location.X - size / 2, Location.Y - size / 2, size, size);
                p.Dispose();
            }
        }

        public override bool isClicked(Point p)
        {
            Rectangle r = new Rectangle(Location.X - size / 2, Location.Y - size / 2, size, size);
            return r.Contains(p);
        }
        public override void pulse()
        {
            if (increase)
            {
                size += 3;
                if (size > 100)
                    increase = false;
            }
            else
            {
                size -= 3;
                if (size <= 50)
                {
                    increase = true;
                }
            }
        }
    }
}