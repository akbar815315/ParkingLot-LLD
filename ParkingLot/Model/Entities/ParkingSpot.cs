using ParkingLot.Model.Enum;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ParkingLot.Model.Entities
{
    public class ParkingSpot
    {
        public int slotId { get; set; }
        public SlotType slotType { get; set; }
        public bool IsOccupied { get; set; }
        public Vehicle vehicle { get; set; }

        public ParkingSpot(int id, SlotType type)
        {
            slotId = id;
            slotType = type;
           
        }

        public void ParkVehicle(Vehicle ob)
        {
            vehicle = ob;
            IsOccupied = true;
        }
        public void UnParkVehicle()
        {
            vehicle = null;
            IsOccupied = false;
        }
    }
}
