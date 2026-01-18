using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Автомобили
{
    public class Automobile
    {
        public Brand MyBrand { get; set; }
        public string Model { get; set; }
        public double Consumption { get; set; }
        public int Price { get; set; }

        public override string ToString()
        {
            return $"{MyBrand.Name} {Model} {Consumption:0.0} на 100L : {Price} ДЕН";
        }
    }
}
