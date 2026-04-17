using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using HouseOfCars.Enums;

namespace HouseOfCars.Entities
{
    // The class Piano contains two cells, NORTH and SOUTH. There's 1 method to find a free box in the piano's cells.
    public class Piano
    {
        public Dictionary<Enums.CellPosition, Cella> cells { get; set; }
        public Piano()
        {
            cells = new Dictionary<Enums.CellPosition, Cella>();
            cells.Add(Enums.CellPosition.NORTH, new Cella());
            cells.Add(Enums.CellPosition.SOUTH, new Cella());
        }

        // Method used to find a free box.
        public ParkPosition? findFreeBox()
        {
            foreach (var cell in cells)
            {
                foreach (var box in cell.Value.boxes)
                {
                    if (!box.Value.isTaken)
                    {
                        // Found a f box, return its position.
                        return new ParkPosition(cell.Key, box.Key);
                    }
                }
            }
            // No free box found, return null.
            return null;
        }

        public 
    }
}
