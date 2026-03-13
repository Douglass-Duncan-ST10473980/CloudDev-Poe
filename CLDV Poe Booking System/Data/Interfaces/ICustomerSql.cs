using CLDV_Poe_Booking_System.Models;
using CLDV_Poe_Booking_System.Models.MasterModels;

namespace CLDV_Poe_Booking_System.Data.Interfaces;

/// <summary>
/// Interface defining all database operations related to customers.
/// This interface acts as a contract for the customer SQL data service.
/// </summary>
public interface ICustomerSql
{
    /// <summary>
    /// Retrieves all customers from the database.
    /// </summary>
    /// <returns>
    /// A list containing all customer records.
    /// </returns>
    Task<List<Customers>> ReadAllCustomersAsync();

    /// <summary>
    /// Retrieves a specific customer using its identifier.
    /// </summary>
    /// <param name="id">
    /// The unique identifier of the customer.
    /// </param>
    /// <returns>
    /// The customer if found, otherwise null.
    /// </returns>
    Task<Customers?> GetCustomerByIDAsync(int? id);

    /// <summary>
    /// Updates an existing customer record.
    /// </summary>
    /// <param name="customer">
    /// The customer object containing updated values.
    /// </param>
    Task UpdateCustomerAsync(Customers customer);

    /// <summary>
    /// Deletes a customer record using its identifier.
    /// </summary>
    /// <param name="id">
    /// The unique identifier of the customer.
    /// </param>
    Task DeleteCustomerAsync(int id);

    /// <summary>
    /// Creates a new customer record in the database.
    /// </summary>
    /// <param name="customer">
    /// The customer object to be inserted.
    /// </param>
    Task CreateCustomerAsync(Customers customer);
}