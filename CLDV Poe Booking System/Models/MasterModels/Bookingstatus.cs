using System.ComponentModel.DataAnnotations;

namespace CLDV_Poe_Booking_System.Models.MasterModels;

/// <summary>
/// Represents the status of a booking.
/// A booking status describes the current state of a booking,
/// for example Pending, Confirmed, or Cancelled.
/// </summary>
public class Bookingstatus
{
    /// <summary>
    /// Unique identifier for the booking status.
    /// </summary>
    [Key]
    public int StatusId { get; set; }

    /// <summary>
    /// Name of the booking status.
    /// </summary>
    [Required]
    [StringLength(50)]
    public string? Status { get; set; }

    /// <summary>
    /// Navigation property linking this status to all related bookings.
    /// One status can be used by many bookings.
    /// </summary>
    public List<Bookings> Bookings { get; set; } = new();
}

/*
    SQL table reference:

    CREATE TABLE dbo.Status (
        StatusId INT IDENTITY(1,1) NOT NULL PRIMARY KEY,
        Status VARCHAR(50) NOT NULL
    );
*/