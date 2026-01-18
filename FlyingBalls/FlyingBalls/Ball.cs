using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace FlyingBalls
{
    [Serializable]
    public class Ball
    {
        public Point Center { get; set; }
        public static readonly int Radius = 25;
        public int State { get; set; }
        private readonly Random random = new Random();

        public Ball(Point center)
        {
            Center = center;
            State = random.Next(3);
        }

        public void draw(Graphics graphics)
        {
            Brush b = null;
            if (State == 0)
            {
                b = new SolidBrush(Color.Yellow);
            }
            else if (State == 1)
            {
                b = new SolidBrush(Color.Blue);
            }
            else
            {
                b = new SolidBrush(Color.Red);
            }
            graphics.FillEllipse(b, Center.X - Radius, Center.Y - Radius, 2 * Radius, 2 * Radius);
            b.Dispose();
        }

        public void move(Point point)
        {
            this.Center = point;
        }

        public bool hit(Point point)
        {
            double d = Math.Pow(point.X - Center.X, 2) + Math.Pow(point.Y - Center.Y, 2);
            return d < Math.Pow(Radius, 2);
        }
    }
}