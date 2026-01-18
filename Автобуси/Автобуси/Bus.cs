using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Автобуси
{
    public class Bus
    {
        public List<Line> Lines { get; set; }
        public string Registration { get; set; }
        public string Name { get; set; }
        public bool IsLocal { get; set; }

        public Bus(string registration, string name, bool isLocal)
        {
            Registration = registration;
            Name = name;
            IsLocal = isLocal;
            Lines = new List<Line>();
        }

        public void addDestination(Line line)
        {
            Lines.Add(line);
        }

        public override string ToString()
        {
            return $"{Name} - {Registration} - {(IsLocal ? "L" : "M")}";
        }
    }
}
