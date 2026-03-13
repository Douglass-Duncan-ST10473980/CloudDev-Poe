using CLDV_Poe_Booking_System.Models;
using CLDV_Poe_Booking_System.Models.MasterModels;

namespace CLDV_Poe_Booking_System.Data.Interfaces;

/// <summary>
/// Interface defining all database operations related to bookings.
/// This acts as a contract that must be implemented by the SQL data service.
/// </summary>
public interface IBookingsSql
{
    /// <summary>
    /// Retrieves all booking records from the database.
    /// </summary>
    /// <returns>
    /// A list containing all bookings.
    /// </returns>
    Task<List<Bookings>> ReadAsync();

    /// <summary>
    /// Updates an existing booking record.
    /// </summary>
    /// <param name="bookings">
    /// The booking object containing updated values.
    /// </param>
    Task UpdateAsync(Bookings bookings);

    /// <summary>
    /// Creates a new booking record in the database.
    /// </summary>
    /// <param name="bookings">
    /// The booking object to be inserted.
    /// </param>
    Task CreateAsync(Bookings bookings);

    /// <summary>
    /// Deletes a booking record using its identifier.
    /// </summary>
    /// <param name="id">
    /// The unique identifier of the booking.
    /// </param>
    Task DeleteAsync(int id);

    /// <summary>
    /// Retrieves a single booking by its identifier.
    /// </summary>
    /// <param name="id">
    /// The unique identifier of the booking.
    /// </param>
    /// <returns>
    /// The booking if found, otherwise null.
    /// </returns>
    Task<Bookings?> GetByIdAsync(int id);

    /// <summary>
    /// Retrieves all events for use in booking dropdown lists.
    /// </summary>
    /// <returns>
    /// A list of all events.
    /// </returns>
    Task<List<Events>> GetAllEventsAsync();

    /// <summary>
    /// Retrieves all customers for use in booking dropdown lists.
    /// </summary>
    /// <returns>
    /// A list of all customers.
    /// </returns>
    Task<List<Customers>> GetAllCustomersAsync();

    /// <summary>
    /// Retrieves all booking statuses for use in booking dropdown lists.
    /// </summary>
    /// <returns>
    /// A list of all booking status records.
    /// </returns>
    Task<List<Bookingstatus>> GetAllBookingStatusAsync();
}