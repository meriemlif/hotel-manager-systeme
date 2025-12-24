using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using HotelManagementSystem.Models;
using HotelManagementSystem.Data;

namespace HotelManagementSystem.Controllers;

// Only FrontDesk and Admin can access Stays
[Authorize(Roles = "FrontDesk,Admin")]
public class StaysController : Controller
{
    private readonly ApplicationDbContext _context;

    public StaysController(ApplicationDbContext context)
    {
        _context = context;
    }

    public IActionResult Index()
    {
        var stays = _context.Stays
            .Include(s => s.Client)
            .Include(s => s.Room)
            .OrderByDescending(s => s.CheckInDate)
            .ToList();
        return View(stays);
    }

    [HttpGet]
    public IActionResult Create()
    {
        ViewBag.Clients = _context.Clients.ToList();
        ViewBag.AvailableRooms = _context.Rooms.Where(r => r.IsAvailable).ToList();
        return View();
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public IActionResult Create(Stay model)
    {
        ViewBag.Clients = _context.Clients.ToList();
        ViewBag.AvailableRooms = _context.Rooms.Where(r => r.IsAvailable).ToList();

        if (!ModelState.IsValid)
            return View(model);

        if (model.CheckOutDate.HasValue && model.CheckOutDate.Value <= model.CheckInDate)
        {
            ModelState.AddModelError("", "La date de départ doit être après la date d'arrivée.");
            return View(model);
        }

        var room = _context.Rooms.FirstOrDefault(r => r.Id == model.RoomId);
        if (room == null || !room.IsAvailable)
        {
            ModelState.AddModelError("", "Selected room is not available.");
            return View(model);
        }

        bool overlaps = _context.Stays.Any(s =>
            s.RoomId == model.RoomId &&
            s.Status != StayStatus.CheckedOut &&
            model.CheckInDate < (s.CheckOutDate ?? DateTime.MaxValue) &&
            (model.CheckOutDate ?? DateTime.MaxValue) > s.CheckInDate);

        if (overlaps)
        {
            ModelState.AddModelError("", "La chambre est déjà réservée sur cette période.");
            return View(model);
        }

        model.Status = StayStatus.Upcoming;

        _context.Stays.Add(model);
        room.IsAvailable = false; // bloquer la chambre pour la réservation
        _context.SaveChanges();

        TempData["SuccessMessage"] = "Séjour planifié avec succès.";
        return RedirectToAction("Index");
    }

    [HttpGet]
    public IActionResult Details(int id)
    {
        var s = _context.Stays
            .Include(x => x.Client)
            .Include(x => x.Room)
            .FirstOrDefault(x => x.Id == id);
        if (s == null) return NotFound();
        return View(s);
    }

    [HttpGet]
    public IActionResult Edit(int id)
    {
        var stay = _context.Stays.FirstOrDefault(x => x.Id == id);
        if (stay == null) return NotFound();
        ViewBag.Clients = _context.Clients.ToList();
        ViewBag.AvailableRooms = _context.Rooms.ToList();
        return View(stay);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public IActionResult Edit(int id, Stay model)
    {
        if (id != model.Id) return NotFound();

        ViewBag.Clients = _context.Clients.ToList();
        ViewBag.AvailableRooms = _context.Rooms.ToList();

        if (!ModelState.IsValid) return View(model);

        var stay = _context.Stays.FirstOrDefault(x => x.Id == id);
        if (stay == null) return NotFound();

        if (stay.RoomId != model.RoomId)
        {
            var oldRoom = _context.Rooms.FirstOrDefault(r => r.Id == stay.RoomId);
            var newRoom = _context.Rooms.FirstOrDefault(r => r.Id == model.RoomId);
            if (newRoom == null || !newRoom.IsAvailable)
            {
                ModelState.AddModelError("", "Selected room is not available.");
                return View(model);
            }
            if (oldRoom != null) oldRoom.IsAvailable = true;
            newRoom.IsAvailable = false;
            stay.RoomId = model.RoomId;
        }

        stay.ClientId = model.ClientId;
        stay.CheckInDate = model.CheckInDate;
        stay.CheckOutDate = model.CheckOutDate;
        stay.Status = model.Status;
        stay.Notes = model.Notes;

        var room = _context.Rooms.FirstOrDefault(r => r.Id == stay.RoomId);
        if (room != null)
        {
            room.IsAvailable = stay.Status == StayStatus.CheckedOut ? true : false;
        }

        _context.SaveChanges();
        return RedirectToAction("Index");
    }

    public IActionResult Delete(int id)
    {
        var stay = _context.Stays
            .Include(s => s.Client)
            .Include(s => s.Room)
            .FirstOrDefault(x => x.Id == id);
        if (stay == null) return NotFound();
        return View(stay);
    }

    [HttpPost, ActionName("Delete")]
    [ValidateAntiForgeryToken]
    public IActionResult DeleteConfirmed(int id)
    {
        var stay = _context.Stays.FirstOrDefault(x => x.Id == id);
        if (stay == null) return NotFound();

        var room = _context.Rooms.FirstOrDefault(r => r.Id == stay.RoomId);
        if (room != null) room.IsAvailable = true;

        _context.Stays.Remove(stay);
        _context.SaveChanges();

        return RedirectToAction("Index");
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public IActionResult CheckIn(int id)
    {
        var stay = _context.Stays.Include(s => s.Room).FirstOrDefault(s => s.Id == id);
        if (stay == null) return NotFound();

        if (stay.Status == StayStatus.CheckedOut)
        {
            TempData["SuccessMessage"] = "Séjour déjà clôturé.";
            return RedirectToAction("Index");
        }

        stay.Status = StayStatus.CheckedIn;
        if (stay.CheckInDate == default)
        {
            stay.CheckInDate = DateTime.Now;
        }
        if (stay.Room != null) stay.Room.IsAvailable = false;

        _context.SaveChanges();
        TempData["SuccessMessage"] = "Check-in effectué.";
        return RedirectToAction("Index");
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public IActionResult Checkout(int id)
    {
        var s = _context.Stays.FirstOrDefault(x => x.Id == id);
        if (s == null) return NotFound();

        s.CheckOutDate = DateTime.Now;
        s.Status = StayStatus.CheckedOut;

        var room = _context.Rooms.FirstOrDefault(r => r.Id == s.RoomId);
        if (room != null) room.IsAvailable = true;

        _context.SaveChanges();

        TempData["SuccessMessage"] = "Checkout effectué.";
        return RedirectToAction("Index");
    }
}