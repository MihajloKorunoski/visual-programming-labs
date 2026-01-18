using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace TV_Store
{
    public class Television
    {
        public string Name { get; set; }
        public int Resolution { get; set; }
        public int Sold { get; set; }


        public Television(string name, int resolution)
        {
            Name = name;
            Resolution = resolution;
            Sold= 0;
        }

        public override string ToString()
        {
            return $"{Name}, Resolution: {Resolution}";
        }
    }
}