using ParkingLot.Model.Enum;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ParkingLot.Model.Entities
{
    public class Vehicle
    {
        public string VehicleNumber { get; set; }
        public VehicleType vehicleType { get; set; }
        public Vehicle(string number, VehicleType type) 
        { 
            VehicleNumber = number;
            vehicleType = type;
        }
    }
}
