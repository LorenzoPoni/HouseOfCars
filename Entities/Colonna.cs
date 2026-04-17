using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HouseOfCars.Entities
{
    public class Colonna
    {
        public List<Piano> piani { get; set; }
        public Colonna()
        {
            piani = new List<Piano>();
            for (int i = 0; i < 25; i++)
            {
                piani.Add(new Piano());
            }
        }
    }
}
