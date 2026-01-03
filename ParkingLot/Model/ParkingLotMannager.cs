using ParkingLot.Model.Entities;
using ParkingLot.Model.Enum;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ParkingLot.Model
{
    public class ParkingLotMannager
    {
        private readonly List<ParkingSpot> _parkingSlot;
        public ParkingLotMannager(List<ParkingSpot> lst)
        {
            _parkingSlot = lst;
        }
        public ParkingSpot getAvailableSlot(VehicleType type)
        {
            return _parkingSlot.FirstOrDefault(x => !x.IsOccupied && x.slotType.ToString() == type.ToString());
        }
    }
}
