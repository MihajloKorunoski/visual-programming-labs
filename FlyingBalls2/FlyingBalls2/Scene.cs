using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace FlyingBalls2
{
    public class Scene
    {
        public List<Ball> Balls { get; set; }
        readonly Random random = new Random();
        public int Height { get; set; }
        public int Width { get; set; }
        public int Hits { get; set; }
        public int Misses { get; set; }
        public int Lives { get; set; }

        public Scene(int width, int height)
        {
            Height = height;
            Width = width;
            Balls = new List<Ball>();
            Hits = 0;
            Misses = 0;
            Lives = 3;
        }

        public void draw(Graphics graphics)
        {
            foreach (Ball b in Balls)
            {
                b.draw(graphics);
                if (b.Center.Y > Height)
                {
                    b.State = -1;
                }
            }
            if (Balls.Count > 0)
            {
                for (int i = Balls.Count - 1; i >= 0; i--)
                {
                    if (Balls[i].State == -1)
                    {
                        Balls.RemoveAt(i);
                        ++Misses;
                        --Lives;
                    }
                }
            }
        }

        public void move()
        {
            foreach (Ball b in Balls)
            {
                b.move(new Point(b.Center.X, b.Center.Y + 10));
            }
        }

        public void addBall()
        {
            Balls.Add(new Ball(new Point(random.Next(2 * Ball.Radius, Height - 2 * Ball.Radius),
                Ball.Radius))); //ne e taman
        }

        public void hit(Point point)
        {
            for (int i = 0; i < Balls.Count; i++)
            {
                if (Balls[i].hit(point))
                {
                    ++Balls[i].State;
                }
            }

            if (Balls.Count > 0)
            {
                for (int i = Balls.Count - 1; i >= 0; --i)
                {
                    if (Balls[i].State == 3)
                    {
                        ++Hits;
                        Balls.RemoveAt(i);
                    }
                }
            }
        }
    }
}