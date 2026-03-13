using System.ComponentModel.DataAnnotations;

namespace CLDV_Poe_Booking_System.Models.MasterModels;

/// <summary>
/// Represents a customer who can make bookings for events.
/// Stores the customer's personal and contact details.
/// </summary>
public class Customers
{
    /// <summary>
    /// Unique identifier for the customer.
    /// </summary>
    [Key]
    public int CustomerId { get; set; }

    /// <summary>
    /// Name of the customer.
    /// </summary>
    [Required]
    [StringLength(100)]
    public string? CustomerName { get; set; }

    /// <summary>
    /// Email address of the customer.
    /// </summary>
    [EmailAddress]
    [StringLength(150)]
    public string? Email { get; set; }

    /// <summary>
    /// Contact phone number of the customer.
    /// </summary>
    [Phone]
    [StringLength(30)]
    public string? Phone { get; set; }

    /// <summary>
    /// Navigation property linking this customer to all related bookings.
    /// One customer can have many bookings.
    /// </summary>
    public List<Bookings> Bookings { get; set; } = new();
}

/*
    SQL table reference:

    CREATE TABLE dbo.Customers (
        CustomerID INT IDENTITY(1,1) NOT NULL PRIMARY KEY,
        CustomerName VARCHAR(100) NOT NULL,
        Email VARCHAR(150) NULL,
        Phone VARCHAR(30) NULL
    );
*/