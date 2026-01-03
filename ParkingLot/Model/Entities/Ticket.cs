using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ParkingLot.Model.Entities
{
    public class Ticket
    {
        public string TicketId { get; set; }
        public DateTime EntryTime { get; set; }
        public Vehicle vehicle { get; set; }
        public ParkingSpot slot { get; set; }
        public Ticket(Vehicle v, ParkingSpot p)
        { 
            TicketId = Guid.NewGuid().ToString();
            EntryTime = DateTime.Now;
            vehicle = v;
            slot = p;

        }
    }
}
