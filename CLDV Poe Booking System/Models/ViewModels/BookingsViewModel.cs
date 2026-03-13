using CLDV_Poe_Booking_System.Models.MasterModels;

namespace CLDV_Poe_Booking_System.Models.ViewModels;

/// <summary>
/// ViewModel used for creating and editing bookings.
/// This model contains the booking object as well as
/// the lists required for dropdown selections.
/// </summary>
public class BookingsViewModel
{
    /// <summary>
    /// The booking being created or edited.
    /// </summary>
    public Bookings Booking { get; set; } = new();

    /// <summary>
    /// List of events used to populate the event dropdown.
    /// </summary>
    public List<Events> EventsList { get; set; } = new();

    /// <summary>
    /// List of booking statuses used to populate the status dropdown.
    /// </summary>
    public List<Bookingstatus> StatusList { get; set; } = new();

    /// <summary>
    /// List of customers used to populate the customer dropdown.
    /// </summary>
    public List<Customers> CustomersList { get; set; } = new();
}