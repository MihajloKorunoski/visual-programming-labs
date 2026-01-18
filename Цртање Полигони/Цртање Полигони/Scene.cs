using System;
using System.Collections.Generic;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Цртање_Полигони
{
    [Serializable]
    public class Scene
    {
         public Polygon MyPolygon { get; set; }
         public List<Polygon> Polygons { get; set; }
         public Point Cursor { get; set; }

         public Scene()
         {
             MyPolygon = new Polygon();
             Polygons = new List<Polygon>();
         }

         public void updateCursor(Point p)
         {
             Cursor = p;
             if (!MyPolygon.isEmpty())
             {
                 MyPolygon.checkIfNearStart(p);
             }
         }

         public void addPoint(Point p)
         {
             MyPolygon.addPoint(p);
             if (MyPolygon.IsCompleted)
             {
                 MyPolygon.nearStart = false;
                 Polygons.Add(MyPolygon);
                 MyPolygon = new Polygon();
             }
         }

         public void draw(Graphics g)
         {
             MyPolygon.draw(g);
             foreach (var polygon in Polygons)
             {
                 polygon.draw(g);
             }

             if (!MyPolygon.isEmpty())
             {
                 Point lastpoint = MyPolygon.getLastPoint();
                 Pen pen = new Pen(Color.Gray);
                 pen.DashStyle = DashStyle.Dot;
                 g.DrawLine(pen,lastpoint,Cursor);
                 pen.Dispose();
             }
         }
    }
}
