using CLDV_Poe_Booking_System.Data;
using CLDV_Poe_Booking_System.Data.Interfaces;
using CLDV_Poe_Booking_System.Models;
using CLDV_Poe_Booking_System.Models.MasterModels;
using Microsoft.AspNetCore.Mvc;

namespace CLDV_Poe_Booking_System.Controllers;

/// <summary>
/// Controller responsible for handling all venue-related operations,
/// including displaying, creating, editing and deleting venue records.
/// </summary>
public class VenuesController : Controller
{
    // Service used to perform venue database operations.
    private readonly IVenuesSql _venuesSql;

    /// <summary>
    /// Constructor for VenuesController.
    /// Dependency injection is used to supply the venue data service.
    /// </summary>
    /// <param name="venuesSql">
    /// Interface responsible for venue SQL operations.
    /// </param>
    public VenuesController(IVenuesSql venuesSql)
    {
        _venuesSql = venuesSql;
    }

    /// <summary>
    /// Displays all venues stored in the database.
    /// </summary>
    /// <returns>
    /// The Index view populated with venue records.
    /// </returns>
    [HttpGet]
    public async Task<IActionResult> Index()
    {
        var venues = await _venuesSql.DisplayTableAsync();
        return View(venues);
    }

    // =========================
    // CREATE
    // =========================

    /// <summary>
    /// Loads the Create Venue page.
    /// </summary>
    /// <returns>
    /// The Create view used to capture venue details.
    /// </returns>
    [HttpGet]
    public IActionResult Create()
    {
        return View();
    }

    /// <summary>
    /// Processes the submitted Create Venue form.
    /// If validation fails, the form is returned with errors.
    /// </summary>
    /// <param name="venues">Venue object submitted by the user.</param>
    /// <returns>
    /// Redirects to Index if successful,
    /// otherwise reloads the Create view.
    /// </returns>
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(Venues venues)
    {
        if (!ModelState.IsValid)
        {
            return View(venues);
        }

        await _venuesSql.AddVenuesAsync(venues);

        return RedirectToAction(nameof(Index));
    }

    // =========================
    // EDIT
    // =========================

    /// <summary>
    /// Loads the Edit Venue page for a specific venue.
    /// </summary>
    /// <param name="id">The unique identifier of the venue.</param>
    /// <returns>
    /// The Edit view with venue data,
    /// or NotFound if the venue does not exist.
    /// </returns>
    [HttpGet]
    public async Task<IActionResult> Edit(int id)
    {
        var venues = await _venuesSql.GetVenuesByIdAsync(id);

        if (venues == null)
        {
            return NotFound();
        }

        return View(venues);
    }

    /// <summary>
    /// Processes the submitted Edit Venue form.
    /// If validation fails, the form is returned with the current data.
    /// </summary>
    /// <param name="venues">Updated venue details.</param>
    /// <returns>
    /// Redirects to Index if successful,
    /// otherwise reloads the Edit view.
    /// </returns>
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(Venues venues)
    {
        if (!ModelState.IsValid)
        {
            return View(venues);
        }

        await _venuesSql.UpdateVenuesAsync(venues);

        return RedirectToAction(nameof(Index));
    }

    

    /// <summary>
    /// Deletes a venue record based on its identifier.
    /// </summary>
    /// <param name="id">The unique identifier of the venue.</param>
    /// <returns>
    /// Redirects to Index after deletion.
    /// </returns>
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Delete(int id)
    {
        await _venuesSql.DeleteVenuesAsync(id);

        return RedirectToAction(nameof(Index));
    }
}