using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ConsoleApp1
{
    struct Weather
    {
        public string City { get; set; }
        public double? Temperature { get; set; }

        public override string ToString()
        {
            return $"{City}: {(Temperature.HasValue ? $"{Temperature.Value}°C" : "нет данных")}";
        }
    }
}
