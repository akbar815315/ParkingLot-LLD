using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using ParkingLot.Model;
using ParkingLot.Model.Entities;
namespace ParkingLotAPP.Services
{
    public class EntryGate
    {
        private readonly ParkingLotMannager _parkingLot;
        public EntryGate(ParkingLotMannager ob) 
        { 
            _parkingLot = ob;
        }
        
        public Ticket GenerateTicket(Vehicle vehicle)
        {
            var slot = _parkingLot.getAvailableSlot(vehicle.vehicleType);
            if (slot == null)
                throw new Exception("NO slot available");
            slot.ParkVehicle(vehicle);
            return new Ticket(vehicle,slot);
        }
    }
}
