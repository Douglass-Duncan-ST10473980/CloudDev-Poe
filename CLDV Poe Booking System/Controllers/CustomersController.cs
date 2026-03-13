using CLDV_Poe_Booking_System.Data.Interfaces;
using CLDV_Poe_Booking_System.Models.MasterModels;
using Microsoft.AspNetCore.Mvc;

namespace CLDV_Poe_Booking_System.Controllers;

/// <summary>
/// Controller responsible for handling all customer-related operations,
/// including displaying, creating, editing, and deleting customer records.
/// </summary>
public class CustomersController : Controller
{
    // Service used to perform customer database operations.
    private readonly ICustomerSql _customerSql;

    /// <summary>
    /// Constructor for CustomersController.
    /// Dependency injection is used to provide the customer data service.
    /// </summary>
    /// <param name="customerSql">
    /// Interface used to access customer-related SQL operations.
    /// </param>
    public CustomersController(ICustomerSql customerSql)
    {
        _customerSql = customerSql;
    }

    /// <summary>
    /// Displays a list of all customers stored in the database.
    /// </summary>
    /// <returns>
    /// The Index view populated with all customer records.
    /// </returns>
    [HttpGet]
    public async Task<IActionResult> Index()
    {
        var customers = await _customerSql.ReadAllCustomersAsync();
        return View(customers);
    }

    /// <summary>
    /// Loads the Create Customer page.
    /// </summary>
    /// <returns>
    /// The Create view used to capture new customer details.
    /// </returns>
    [HttpGet]
    public IActionResult Create()
    {
        return View();
    }

    /// <summary>
    /// Processes the submitted Create Customer form.
    /// If validation fails, the form is returned with error messages.
    /// </summary>
    /// <param name="customer">Customer object submitted by the user.</param>
    /// <returns>
    /// Redirects to the Bookings Create page if successful,
    /// otherwise reloads the Create view.
    /// </returns>
    [HttpPost]
    public async Task<IActionResult> Create(Customers customer)
    {
        if (!ModelState.IsValid)
            return View(customer);

        await _customerSql.CreateCustomerAsync(customer);

        // After creating a customer, the user is redirected to create a booking.
        return RedirectToAction(nameof(Create), "Bookings");
    }

    /// <summary>
    /// Loads the Edit Customer page for a specific customer.
    /// Returns an error if the id is missing or invalid.
    /// </summary>
    /// <param name="id">The unique identifier of the customer.</param>
    /// <returns>
    /// The Edit view with customer data,
    /// BadRequest if id is null,
    /// or NotFound if the customer does not exist.
    /// </returns>
    [HttpGet]
    public async Task<IActionResult> Edit(int? id)
    {
        if (id == null)
            return BadRequest();

        var customer = await _customerSql.GetCustomerByIDAsync(id);

        if (customer == null)
            return NotFound();

        return View(customer);
    }

    /// <summary>
    /// Processes the submitted Edit Customer form.
    /// If validation fails, the form is returned with the current data.
    /// </summary>
    /// <param name="customer">Updated customer details.</param>
    /// <returns>
    /// Redirects to the Customers Index page if successful,
    /// otherwise reloads the Edit view.
    /// </returns>
    [HttpPost]
    public async Task<IActionResult> Edit(Customers customer)
    {
        if (!ModelState.IsValid)
            return View(customer);

        await _customerSql.UpdateCustomerAsync(customer);

        return RedirectToAction(nameof(Index), "Customers");
    }

    /// <summary>
    /// Deletes a customer record based on its identifier.
    /// Returns an error if the id is not provided.
    /// </summary>
    /// <param name="id">The unique identifier of the customer to delete.</param>
    /// <returns>
    /// Redirects to the Customers Index page after deletion.
    /// </returns>
    [HttpPost]
    public async Task<IActionResult> Delete(int? id)
    {
        if (id == null)
            return BadRequest();

        await _customerSql.DeleteCustomerAsync(id.Value);

        return RedirectToAction(nameof(Index), "Customers");
    }
}