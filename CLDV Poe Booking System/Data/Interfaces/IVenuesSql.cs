using CLDV_Poe_Booking_System.Models;
using CLDV_Poe_Booking_System.Models.MasterModels;

namespace CLDV_Poe_Booking_System.Data.Interfaces;

/// <summary>
/// Interface defining all database operations related to venues.
/// This interface acts as a contract for the venue SQL data service.
/// </summary>
public interface IVenuesSql
{
    /// <summary>
    /// Retrieves all venues from the database.
    /// Used to display the venue table in the Index view.
    /// </summary>
    /// <returns>
    /// A list containing all venue records.
    /// </returns>
    Task<List<Venues>> DisplayTableAsync();

    /// <summary>
    /// Retrieves a specific venue using its identifier.
    /// </summary>
    /// <param name="id">
    /// The unique identifier of the venue.
    /// </param>
    /// <returns>
    /// The venue if found, otherwise null.
    /// </returns>
    Task<Venues?> GetVenuesByIdAsync(int id);

    /// <summary>
    /// Inserts a new venue record into the database.
    /// </summary>
    /// <param name="venues">
    /// The venue object to be created.
    /// </param>
    Task AddVenuesAsync(Venues venues);

    /// <summary>
    /// Deletes a venue record using its identifier.
    /// </summary>
    /// <param name="id">
    /// The unique identifier of the venue.
    /// </param>
    Task DeleteVenuesAsync(int id);

    /// <summary>
    /// Updates an existing venue record.
    /// </summary>
    /// <param name="venues">
    /// The venue object containing updated values.
    /// </param>
    Task UpdateVenuesAsync(Venues venues);
}