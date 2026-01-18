using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace WindowsFormAppPt2
{
    public class Destination
    {
        public string Name { get; set; }
        public int Price { get; set; }
        public int Distance { get; set; }


        public Destination(string name, int price, int distance)
        {
            Name = name;
            Price = price;
            Distance = distance;
        }

        public override string ToString()
        {
            return string.Format("{0}\t{1} km - {2} EUR", Name, Distance, Price);
        }
    }
}