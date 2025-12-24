using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using HotelManagementSystem.Data;
using HotelManagementSystem.Models;

namespace HotelManagementSystem.Controllers;

[Authorize(Roles = "FrontDesk,Admin")]
public class HousekeepingController : Controller
{
    private readonly ApplicationDbContext _context;

    public HousekeepingController(ApplicationDbContext context)
    {
        _context = context;
    }

    public IActionResult Index(CleaningStatus? status)
    {
        var query = _context.Rooms.AsQueryable();
        if (status.HasValue)
        {
            query = query.Where(r => r.CleaningStatus == status.Value);
        }

        var rooms = query.OrderBy(r => r.RoomNumber).ToList();
        ViewBag.SelectedStatus = status;
        return View(rooms);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public IActionResult SetStatus(int id, CleaningStatus status)
    {
        var room = _context.Rooms.FirstOrDefault(r => r.Id == id);
        if (room == null) return NotFound();

        room.CleaningStatus = status;
        _context.SaveChanges();
        return RedirectToAction(nameof(Index));
    }
}