using System.ComponentModel.DataAnnotations;

namespace CLDV_Poe_Booking_System.Models.MasterModels;

/// <summary>
/// Represents a booking made by a customer for a specific event.
/// This model stores the core booking details and links to the
/// related event, customer and booking status records.
/// </summary>
public class Bookings
{
    /// <summary>
    /// Unique identifier for the booking record.
    /// </summary>
    [Key]
    public int BookingsId { get; set; }

    /// <summary>
    /// Foreign key linking the booking to an event.
    /// </summary>
    [Required]
    public int EventId { get; set; }

    /// <summary>
    /// Foreign key linking the booking to a customer.
    /// </summary>
    [Required]
    public int CustomerId { get; set; }

    /// <summary>
    /// Foreign key linking the booking to its current status.
    /// </summary>
    [Required]
    public int StatusId { get; set; }

    /// <summary>
    /// Stores the number of tickets included in the booking.
    /// This field is optional.
    /// </summary>
    public int? NumberOfTickets { get; set; }

    /// <summary>
    /// Stores the date on which the booking was made.
    /// This field is optional.
    /// </summary>
    public DateTime? BookingDate { get; set; }

    /// <summary>
    /// Navigation property linking this booking to its related event.
    /// </summary>
    public Events? Event { get; set; }

    /// <summary>
    /// Navigation property linking this booking to its related customer.
    /// </summary>
    public Customers? Customer { get; set; }

    /// <summary>
    /// Navigation property linking this booking to its related booking status.
    /// </summary>
    public Bookingstatus? Statuses { get; set; }
}

/*
    SQL table reference:

    CREATE TABLE dbo.Bookings (
        BookingsId INT IDENTITY(1,1) NOT NULL PRIMARY KEY,
        EventId INT NOT NULL,
        CustomerID INT NOT NULL,
        StatusId INT NOT NULL,
        NumberOfTickets INT NULL,
        BookingDate DATE NULL,

        CONSTRAINT FK_Bookings_Events
            FOREIGN KEY (EventId) REFERENCES dbo.Events(EventId),

        CONSTRAINT FK_Bookings_Customers
            FOREIGN KEY (CustomerID) REFERENCES dbo.Customers(CustomerID),

        CONSTRAINT FK_Bookings_Status
            FOREIGN KEY (StatusId) REFERENCES dbo.Status(StatusId)
    );
*/