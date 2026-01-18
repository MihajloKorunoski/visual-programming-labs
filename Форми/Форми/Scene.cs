using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Форми
{
    public class Scene
    {
        public List<Shape> Shapes { get; set; }
        public Shape SelectedShape { get; set; }

        public Scene()
        {
            Shapes = new List<Shape>();
        }

        public void addShape(Shape shape)
        {
            Shapes.Add(shape);
        }

        public void drawAll(Graphics g)
        {
            foreach (var s in Shapes)
            {
                s.draw(g);
            }
        }

        public bool click(Point p)
        {
            foreach (Shape shape in Shapes)
            {
                if (shape.isClicked(p))
                {
                    
                    if (SelectedShape != null)
                    {
                        SelectedShape.isSelected = false;
                    }
                    shape.isSelected = true;
                    SelectedShape = shape;
                    return true;

                }
            }
            return false;
        }

        public void pulse()
        {
            foreach (var s in Shapes)
            {
                s.pulse();
            }
        }
    }
}