using System.ComponentModel.DataAnnotations;

namespace CLDV_Poe_Booking_System.Models.MasterModels;

/// <summary>
/// Represents an event that can be booked by customers.
/// Each event is linked to a venue and can have multiple bookings.
/// </summary>
public class Events
{
    /// <summary>
    /// Unique identifier for the event.
    /// </summary>
    [Key]
    public int EventId { get; set; }

    /// <summary>
    /// Name of the event.
    /// </summary>
    [Required]
    [StringLength(150)]
    public string EventName { get; set; }

    /// <summary>
    /// Date on which the event takes place.
    /// This field is optional.
    /// </summary>
    public DateTime? EventDate { get; set; }

    /// <summary>
    /// Foreign key linking the event to a venue.
    /// </summary>
    [Required]
    public int VenueId { get; set; }

    /// <summary>
    /// Navigation property linking this event to its venue.
    /// One venue can host many events.
    /// </summary>
    public Venues? Venue { get; set; }

    /// <summary>
    /// Navigation property linking this event to all related bookings.
    /// One event can have many bookings.
    /// </summary>
    public List<Bookings> Bookings { get; set; } = new();
}

/*
    SQL table reference:

    CREATE TABLE dbo.Events (
        EventId INT IDENTITY(1,1) NOT NULL PRIMARY KEY,
        EventName VARCHAR(120) NOT NULL,
        EventDate DATE NULL,
        VenueId INT NOT NULL,

        CONSTRAINT FK_Events_Venues
            FOREIGN KEY (VenueId) REFERENCES dbo.Venues(VenueId)
    );
*/