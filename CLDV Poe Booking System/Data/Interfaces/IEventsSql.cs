using CLDV_Poe_Booking_System.Models;
using CLDV_Poe_Booking_System.Models.MasterModels;

namespace CLDV_Poe_Booking_System.Data.Interfaces;

/// <summary>
/// Interface defining all database operations related to events.
/// This interface serves as a contract for the event SQL data service.
/// </summary>
public interface IEventsSql
{
    /// <summary>
    /// Retrieves all events from the database.
    /// </summary>
    /// <returns>
    /// A list containing all event records.
    /// </returns>
    Task<List<Events>> ReadEventsAsync();

    /// <summary>
    /// Creates a new event record in the database.
    /// </summary>
    /// <param name="events">
    /// The event object to be inserted.
    /// </param>
    Task CreateEventsAsync(Events events);

    /// <summary>
    /// Retrieves all venues for use in event dropdown lists.
    /// </summary>
    /// <returns>
    /// A list containing all venue records.
    /// </returns>
    Task<List<Venues>> GetAllVenuesAsync();

    /// <summary>
    /// Deletes an event record using its identifier.
    /// </summary>
    /// <param name="id">
    /// The unique identifier of the event.
    /// </param>
    Task DeleteEventsAsync(int id);

    /// <summary>
    /// Retrieves a specific event using its identifier.
    /// </summary>
    /// <param name="id">
    /// The unique identifier of the event.
    /// </param>
    /// <returns>
    /// The event if found, otherwise null.
    /// </returns>
    Task<Events?> GetEventsByIdAsync(int id);

    /// <summary>
    /// Updates an existing event record.
    /// </summary>
    /// <param name="events">
    /// The event object containing updated values.
    /// </param>
    Task UpdateEventsAsync(Events events);
}