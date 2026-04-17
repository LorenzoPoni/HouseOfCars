using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using HouseOfCars.Enums;

namespace HouseOfCars.Entities
{
    public class ParkPosition
    {
        public CellPosition cellPosition { get; set; }
        public BoxPosition boxPosition { get; set; }
        public ParkPosition(CellPosition cellPosition, BoxPosition boxPosition)
        {
            this.cellPosition = cellPosition;
            this.boxPosition = boxPosition;
        }
    }
}
