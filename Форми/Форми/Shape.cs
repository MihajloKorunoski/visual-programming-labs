using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Форми
{
    public abstract class Shape
    {
        public Point Location { get; set; }
        public Color Colour { get; set; }
        public bool isSelected { get; set; }
        public bool increase = true;

        public Shape(Point location, Color colour)
        {
            Location = location;
            Colour = colour;
            isSelected = false;
        }

        public abstract void draw(Graphics g);

        public abstract bool isClicked(Point p);

        public abstract void pulse();

    }
}
