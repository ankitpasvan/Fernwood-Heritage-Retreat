using HotelBookingSystem.Data;
using HotelBookingSystem.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace HotelBookingSystem.Controllers;

[Authorize(Roles = "Admin")]
public class AdminHotelProfileController : Controller
{
    private readonly ApplicationDbContext _context;

    public AdminHotelProfileController(ApplicationDbContext context)
    {
        _context = context;
    }

    // GET: /AdminHotelProfile/Edit
    [HttpGet]
    public async Task<IActionResult> Edit()
    {
        var profile = await _context.HotelProfiles.FindAsync(1);
        if (profile == null) return NotFound();
        return View(profile);
    }

    // POST: /AdminHotelProfile/Edit
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(HotelProfile model)
    {
        if (model.HotelProfileId != 1) return BadRequest();
        if (!ModelState.IsValid) return View(model);

        var profile = await _context.HotelProfiles.FindAsync(1);
        if (profile == null) return NotFound();

        profile.HotelName = model.HotelName;
        profile.Tagline = model.Tagline;
        profile.Address = model.Address;
        profile.City = model.City;
        profile.State = model.State;
        profile.Phone = model.Phone;
        profile.Email = model.Email;
        profile.Description = model.Description;
        profile.LogoUrl = model.LogoUrl;
        profile.HeroImageUrl = model.HeroImageUrl;
        profile.CheckInTime = model.CheckInTime;
        profile.CheckOutTime = model.CheckOutTime;

        await _context.SaveChangesAsync();

        TempData["SuccessMessage"] = "Hotel profile updated.";
        return RedirectToAction("Edit");
    }
}
