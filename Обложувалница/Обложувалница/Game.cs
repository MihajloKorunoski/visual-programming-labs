using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Обложувалница
{
    public class Game
    {
        public Team Home { get; set; }
        public Team Away { get; set; }
        public string Code { get; set; }
        public decimal[] coeficients { get; set; }

        public Game()
        {
            coeficients = new decimal[3];
        }

        public override string ToString()
        {
            return $"{Code} - {Home} vs {Away}";
        }
    }
}
