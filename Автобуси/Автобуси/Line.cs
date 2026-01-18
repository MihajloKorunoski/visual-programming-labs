using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Cryptography;
using System.Text;
using System.Threading.Tasks;

namespace Автобуси
{
    public class Line
    {
        public string Destination { get; set; }
        public int Hour { get; set; }
        public int Minutes { get; set; }
        public int Price { get; set; }

        public Line(string destination,int hour,int minutes,int price)
        {
            Destination=destination;
            Hour=hour;
            Minutes=minutes;
            Price=price;
        }
        public override string ToString()
        {
            return $"{Hour:00}:{Minutes:00} - {Destination} - {Price} Ден.";
        }
    }
}
