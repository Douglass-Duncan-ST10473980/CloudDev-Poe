using CLDV_Poe_Booking_System.Models.MasterModels;

namespace CLDV_Poe_Booking_System.Models.ViewModels;

public class EventsViewModel
{
    public Events? Events { get; set; } = new();
    public List<Venues> VenuesList { get; set; } = new();
}