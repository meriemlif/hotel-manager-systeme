using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using HotelManagementSystem.Models;
using HotelManagementSystem.Data;

namespace HotelManagementSystem.Controllers;

public class ReservationsController : Controller
{
    private readonly ApplicationDbContext _context;

    public ReservationsController(ApplicationDbContext context)
    {
        _context = context;
    }

    public IActionResult Index()
    {
        var reservations = _context.Reservations
            .Include(r => r.Client)
            .Include(r => r.Room)
            .ToList();
        return View(reservations);
    }

    public IActionResult Create()
    {
        ViewBag.Clients = _context.Clients.ToList();
        ViewBag.AvailableRooms = _context.Rooms.Where(r => r.IsAvailable).ToList();
        return View();
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public IActionResult Create(Reservation reservation)
    {
        if (ModelState.IsValid)
        {
            var clientExists = _context.Clients.Any(c => c.Id == reservation.ClientId);
            if (!clientExists)
            {
                ModelState.AddModelError("", "Selected client does not exist.");
                ViewBag.Clients = _context.Clients.ToList();
                ViewBag.AvailableRooms = _context.Rooms.Where(r => r.IsAvailable).ToList();
                return View(reservation);
            }

            if (reservation.CheckOutDate <= reservation.CheckInDate)
            {
                ModelState.AddModelError("", "Check-out date must be after check-in date.");
                ViewBag.Clients = _context.Clients.ToList();
                ViewBag.AvailableRooms = _context.Rooms.Where(r => r.IsAvailable).ToList();
                return View(reservation);
            }

            var room = _context.Rooms.FirstOrDefault(r => r.Id == reservation.RoomId);
            if (room == null)
            {
                ModelState.AddModelError("", "Selected room does not exist.");
                ViewBag.Clients = _context.Clients.ToList();
                ViewBag.AvailableRooms = _context.Rooms.Where(r => r.IsAvailable).ToList();
                return View(reservation);
            }

            // Check for overlapping reservations (Confirmed only)
            bool overlaps = _context.Reservations.Any(r =>
                r.RoomId == reservation.RoomId &&
                r.Status == Models.ReservationStatus.Confirmed &&
                reservation.CheckInDate < r.CheckOutDate &&
                reservation.CheckOutDate > r.CheckInDate
            );
            if (overlaps)
            {
                ModelState.AddModelError("", "Room is not available for the selected dates.");
                ViewBag.Clients = _context.Clients.ToList();
                ViewBag.AvailableRooms = _context.Rooms.Where(r => r.IsAvailable).ToList();
                return View(reservation);
            }

            reservation.Status = Models.ReservationStatus.Confirmed;
            _context.Reservations.Add(reservation);
            _context.SaveChanges();
            TempData["SuccessMessage"] = "Reservation created successfully.";
            return RedirectToAction("Index");
        }

        ViewBag.Clients = _context.Clients.ToList();
        ViewBag.AvailableRooms = _context.Rooms.Where(r => r.IsAvailable).ToList();
        return View(reservation);
    }

    public IActionResult Edit(int id)
    {
        var reservation = _context.Reservations.FirstOrDefault(r => r.Id == id);
        if (reservation == null) return NotFound();
        ViewBag.Clients = _context.Clients.ToList();
        ViewBag.AvailableRooms = _context.Rooms.ToList();
        return View(reservation);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public IActionResult Edit(int id, Reservation reservation)
    {
        if (id != reservation.Id) return NotFound();

        if (ModelState.IsValid)
        {
            if (reservation.CheckOutDate <= reservation.CheckInDate)
            {
                ModelState.AddModelError("", "Check-out date must be after check-in date.");
                ViewBag.Clients = _context.Clients.ToList();
                ViewBag.AvailableRooms = _context.Rooms.ToList();
                return View(reservation);
            }

            bool overlaps = _context.Reservations.Any(r =>
                r.Id != reservation.Id &&
                r.RoomId == reservation.RoomId &&
                r.Status == Models.ReservationStatus.Confirmed &&
                reservation.CheckInDate < r.CheckOutDate &&
                reservation.CheckOutDate > r.CheckInDate
            );
            if (overlaps)
            {
                ModelState.AddModelError("", "Room is not available for the selected dates.");
                ViewBag.Clients = _context.Clients.ToList();
                ViewBag.AvailableRooms = _context.Rooms.ToList();
                return View(reservation);
            }

            reservation.Status = Models.ReservationStatus.Confirmed;
            _context.Update(reservation);
            _context.SaveChanges();
            return RedirectToAction("Index");
        }

        ViewBag.Clients = _context.Clients.ToList();
        ViewBag.AvailableRooms = _context.Rooms.ToList();
        return View(reservation);
    }

    public IActionResult Delete(int id)
    {
        var reservation = _context.Reservations
            .Include(r => r.Client)
            .Include(r => r.Room)
            .FirstOrDefault(r => r.Id == id);
        if (reservation == null) return NotFound();
        return View(reservation);
    }

    [HttpPost, ActionName("Delete")]
    [ValidateAntiForgeryToken]
    public IActionResult DeleteConfirmed(int id)
    {
        var reservation = _context.Reservations.Find(id);
        if (reservation == null) return NotFound();
        _context.Reservations.Remove(reservation);
        _context.SaveChanges();
        return RedirectToAction("Index");
    }
}
