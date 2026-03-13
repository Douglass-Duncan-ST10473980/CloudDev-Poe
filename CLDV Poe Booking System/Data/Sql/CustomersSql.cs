using CLDV_Poe_Booking_System.Data.Interfaces;
using CLDV_Poe_Booking_System.Models.MasterModels;
using Microsoft.Data.SqlClient;

namespace CLDV_Poe_Booking_System.Data.Sql;

/// <summary>
/// SQL data service responsible for all customer-related database operations.
/// This class implements the ICustomerSql contract.
/// </summary>
public class CustomersSql : ICustomerSql
{
    // Factory used to create SQL Server database connections.
    private readonly SqlConnectionFactory _sqlConnection;

    /// <summary>
    /// Constructor for CustomersSql.
    /// </summary>
    /// <param name="sqlConnection">
    /// Factory used to create SQL connections.
    /// </param>
    public CustomersSql(SqlConnectionFactory sqlConnection)
    {
        _sqlConnection = sqlConnection;
    }

    /// <summary>
    /// Retrieves all customer records from the database.
    /// </summary>
    /// <returns>
    /// A list containing all customers.
    /// </returns>
    public async Task<List<Customers>> ReadAllCustomersAsync()
    {
        const string selectStatement = @"
            SELECT *
            FROM Customers";

        var customersList = new List<Customers>();

        using SqlConnection conn = _sqlConnection.CreateConnection();
        using SqlCommand cmd = new SqlCommand(selectStatement, conn);

        await conn.OpenAsync();

        using SqlDataReader reader = await cmd.ExecuteReaderAsync();

        while (await reader.ReadAsync())
        {
            var customer = new Customers
            {
                CustomerId = (int)reader["CustomerID"],
                CustomerName = reader["CustomerName"].ToString(),
                Email = reader["Email"].ToString(),
                Phone = reader["Phone"].ToString()
            };

            customersList.Add(customer);
        }

        return customersList;
    }

    /// <summary>
    /// Retrieves a single customer record using its identifier.
    /// </summary>
    /// <param name="id">The unique identifier of the customer.</param>
    /// <returns>
    /// The customer if found, otherwise null.
    /// </returns>
    public async Task<Customers?> GetCustomerByIDAsync(int? id)
    {
        const string selectStatement = @"
            SELECT *
            FROM Customers
            WHERE CustomerID = @id";

        using SqlConnection conn = _sqlConnection.CreateConnection();
        using SqlCommand cmd = new SqlCommand(selectStatement, conn);

        cmd.Parameters.AddWithValue("@id", id);

        await conn.OpenAsync();

        using SqlDataReader reader = await cmd.ExecuteReaderAsync();

        if (await reader.ReadAsync())
        {
            return new Customers
            {
                CustomerId = (int)reader["CustomerID"],
                CustomerName = reader["CustomerName"].ToString(),
                Email = reader["Email"].ToString(),
                Phone = reader["Phone"].ToString()
            };
        }

        return null;
    }

    /// <summary>
    /// Inserts a new customer record into the database.
    /// </summary>
    /// <param name="customer">The customer object to be created.</param>
    public async Task CreateCustomerAsync(Customers customer)
    {
        const string insertStatement = @"
            INSERT INTO Customers
                (CustomerName, Email, Phone)
            VALUES
                (@name, @email, @phone)";

        using SqlConnection conn = _sqlConnection.CreateConnection();
        using SqlCommand cmd = new SqlCommand(insertStatement, conn);

        cmd.Parameters.AddWithValue("@name", customer.CustomerName);
        cmd.Parameters.AddWithValue("@email", customer.Email);
        cmd.Parameters.AddWithValue("@phone", customer.Phone);

        await conn.OpenAsync();
        await cmd.ExecuteNonQueryAsync();
    }

    /// <summary>
    /// Updates an existing customer record.
    /// </summary>
    /// <param name="customer">The customer object containing updated values.</param>
    public async Task UpdateCustomerAsync(Customers customer)
    {
        const string updateStatement = @"
            UPDATE Customers
            SET
                CustomerName = @name,
                Email = @email,
                Phone = @phone
            WHERE CustomerID = @id";

        using SqlConnection conn = _sqlConnection.CreateConnection();
        using SqlCommand cmd = new SqlCommand(updateStatement, conn);

        cmd.Parameters.AddWithValue("@id", customer.CustomerId);
        cmd.Parameters.AddWithValue("@name", customer.CustomerName);
        cmd.Parameters.AddWithValue("@email", customer.Email);
        cmd.Parameters.AddWithValue("@phone", customer.Phone);

        await conn.OpenAsync();
        await cmd.ExecuteNonQueryAsync();
    }

    /// <summary>
    /// Deletes a customer record using its identifier.
    /// </summary>
    /// <param name="id">The unique identifier of the customer.</param>
    public async Task DeleteCustomerAsync(int id)
    {
        const string deleteStatement = @"
            DELETE FROM Customers
            WHERE CustomerID = @id";

        using SqlConnection conn = _sqlConnection.CreateConnection();
        using SqlCommand cmd = new SqlCommand(deleteStatement, conn);

        cmd.Parameters.AddWithValue("@id", id);

        await conn.OpenAsync();
        await cmd.ExecuteNonQueryAsync();
    }
}