using ParkingLot.Model;
using ParkingLot.Model.Entities;
using ParkingLot.Model.Enum;
using ParkingLot.Services;
using ParkingLotAPP.Services;

class Program
{
    static void Main()
    {
        var slots = new List<ParkingSpot>
        {
            new ParkingSpot(1, SlotType.Car),
            new ParkingSpot(2, SlotType.Car),
            new ParkingSpot(3, SlotType.Bike)
        };

        var parkingLot = new ParkingLotMannager(slots);
        var entryGate = new EntryGate(parkingLot);
        var exitGate = new ExitGate(new PricingService());

        var vehicle = new Vehicle("UP16AB1234", VehicleType.Car);

        Ticket ticket = entryGate.GenerateTicket(vehicle);
        Console.WriteLine($"Ticket: {ticket.TicketId}");

        Thread.Sleep(2000);

        double fee = exitGate.Exit(ticket);
        Console.WriteLine($"Fee Paid: ₹{fee}");
    }
}