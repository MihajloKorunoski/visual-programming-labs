using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Аеродроми
{
    public class Airport
    {
        public string City { get; set; }
        public string Name { get; set; }
        public string Shortcut { get; set; }
        public List<Destination> Destinations { get; set; }

        public Airport(string city, string name, string shortcut)
        {
            City = city;
            Name = name;
            Shortcut = shortcut;
            Destinations = new List<Destination>();
        }

        public Airport()
        {
            Destinations = new List<Destination>();
        }

        public override string ToString()
        {
            return $"{Shortcut} - {Name} - {City}";
        }
    }
}