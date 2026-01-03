using ParkingLot.Model.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ParkingLot.Services
{
    public class ExitGate
    {
        private readonly PricingService _pricingService;
        public ExitGate(PricingService ob) 
        {
            _pricingService = ob;
        }
        public double Exit(Ticket ticket)
        {
            double fee = _pricingService.CalculateFee(ticket.EntryTime);
            ticket.slot.UnParkVehicle();
            return fee;

        }
    }
}
