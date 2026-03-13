using System.ComponentModel.DataAnnotations;

namespace CLDV_Poe_Booking_System.Models.MasterModels;

/// <summary>
/// Represents a venue where events can take place.
/// A venue can host multiple events.
/// </summary>
public class Venues
{
    /// <summary>
    /// Unique identifier for the venue.
    /// </summary>
    [Key]
    public int VenueId { get; set; }

    /// <summary>
    /// Name of the venue.
    /// </summary>
    [Required]
    [StringLength(100)]
    public string VenueName { get; set; }

    /// <summary>
    /// Physical address of the venue.
    /// This field is optional.
    /// </summary>
    [StringLength(200)]
    public string? VenueAddress { get; set; }

    /// <summary>
    /// Contact email address for the venue.
    /// </summary>
    [EmailAddress]
    [StringLength(150)]
    public string? VenueContactEmail { get; set; }

    /// <summary>
    /// URL of the venue image.
    /// Used for displaying the venue picture in the system.
    /// </summary>
    [Url]
    [StringLength(300)]
    public string? VenueImageUrl { get; set; }

    /// <summary>
    /// Maximum number of people the venue can hold.
    /// </summary>
    [Range(0, 400)]
    public int Capacity { get; set; }

    /// <summary>
    /// Navigation property linking this venue to all related events.
    /// One venue can host many events.
    /// </summary>
    public List<Events> Events { get; set; } = new();
}

/*
    SQL table reference:

    CREATE TABLE dbo.Venues (
        VenueId INT IDENTITY(1,1) NOT NULL PRIMARY KEY,
        VenueName VARCHAR(100) NOT NULL,
        VenueAddress VARCHAR(200) NULL,
        VenueContactEmail VARCHAR(150) NULL,
        VenueImageUrl VARCHAR(300) NULL,
        Capacity INT NULL
    );
*/