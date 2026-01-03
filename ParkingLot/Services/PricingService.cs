using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ParkingLot.Services
{
    public class PricingService
    {
        public double CalculateFee(DateTime entryTime)
        {
            var hours = Math.Ceiling((DateTime.Now - entryTime).TotalHours);
            return hours * 50;
        }
    }
}
