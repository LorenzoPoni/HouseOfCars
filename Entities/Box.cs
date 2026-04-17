using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HouseOfCars.Entities
{
    public class Box
    {
        public bool isTaken { get; set; }
        public Box()
        {
            isTaken = false;
        }
    }
}
