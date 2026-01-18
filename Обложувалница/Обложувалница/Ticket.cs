using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Обложувалница
{
    public class Ticket
    {
        public Game game { get; set; }
        public int type { get; set; }

        public override string ToString()
        {
            return $"{game.Home.Name} vs {game.Away.Name} : {(type==0? "1" : type==1? "X" : "2")}";
        }
    }
}
