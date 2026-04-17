using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using HouseOfCars.Enums;

namespace HouseOfCars.Entities
{
    // Class cell contains two boxes, EAST and OVEST. You can take or free a box.
    public class Cella
    {
        public Dictionary<BoxPosition, Box> boxes { get; set; }
        public Cella()
        {
            boxes = new Dictionary<BoxPosition, Box>();
            boxes.Add(BoxPosition.EAST, new Box());
            boxes.Add(BoxPosition.OVEST, new Box());
        }

        public bool takeBox(BoxPosition position)
        {
            // Box is already taken
            if (boxes[position].isTaken)
            {
                return false;
            }
            // Box taken
            else
            {
                boxes[position].isTaken = true;
                return true;
            }
        }

        public bool freeBox(BoxPosition position)
        {
            // Box is already free
            if (!boxes[position].isTaken)
            {
                return false;
            }
            // Box freed
            else
            {
                boxes[position].isTaken = false;
                return true;
            }
        }
    }
}
