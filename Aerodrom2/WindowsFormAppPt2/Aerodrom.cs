using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace WindowsFormAppPt2
{
    public class Aerodrom
    {
        public string Name{ get; set; }
        public string City {get; set; }
        public string Code { get; set; }
        public List<Destination> Destinations { get; set; }
        public Aerodrom(string name, string city, string code)
        {
            Name = name;
            City = city;
            Code = code;
            Destinations = new List<Destination>();
        }
        public Aerodrom()
        {
            Destinations = new List<Destination>();
        }

        public override string ToString()
        {
            return string.Format("{0} - {1} - {2}", Code, Name, City);
        }
    }
}
