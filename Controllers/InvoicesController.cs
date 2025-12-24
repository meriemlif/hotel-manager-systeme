using HotelManagementSystem.Data;
using HotelManagementSystem.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace HotelManagementSystem.Controllers;

[Authorize(Roles = "FrontDesk,Admin")]
public class InvoicesController : Controller
{
    private readonly ApplicationDbContext _context;
    private const decimal TaxRate = 0.10m; // 10% tax; adjust as needed

    public InvoicesController(ApplicationDbContext context)
    {
        _context = context;
    }

    [HttpGet]
    public IActionResult Reservation(int id)
    {
        var reservation = _context.Reservations
            .Include(r => r.Client)
            .Include(r => r.Room)
            .FirstOrDefault(r => r.Id == id);

        if (reservation == null || reservation.Room == null)
            return NotFound();

        var vm = BuildFromReservation(reservation);
        return View("Invoice", vm);
    }

    [HttpGet]
    public IActionResult Stay(int id)
    {
        var stay = _context.Stays
            .Include(s => s.Client)
            .Include(s => s.Room)
            .FirstOrDefault(s => s.Id == id);

        if (stay == null || stay.Room == null)
            return NotFound();

        var vm = BuildFromStay(stay);
        return View("Invoice", vm);
    }

    private InvoiceViewModel BuildFromReservation(Reservation reservation)
    {
        var nights = Math.Max(1, (reservation.CheckOutDate.Date - reservation.CheckInDate.Date).Days);
        var rate = reservation.Room?.PricePerNight ?? 0m;
        var subtotal = nights * rate;
        var tax = subtotal * TaxRate;

        return new InvoiceViewModel
        {
            InvoiceNumber = BuildInvoiceNumber("RES", reservation.Id),
            IssuedAt = DateTime.UtcNow,
            ClientName = reservation.Client?.FullName ?? "Walk-in",
            ClientEmail = reservation.Client?.Email,
            ClientPhone = reservation.Client?.Phone,
            RoomNumber = reservation.Room?.RoomNumber ?? string.Empty,
            RoomType = reservation.Room?.Type.ToString() ?? string.Empty,
            CheckInDate = reservation.CheckInDate,
            CheckOutDate = reservation.CheckOutDate,
            Nights = nights,
            NightlyRate = rate,
            Subtotal = subtotal,
            TaxAmount = tax,
            Total = subtotal + tax,
            ReferenceType = "Reservation",
            ReferenceId = reservation.Id,
            ReferenceStatus = reservation.Status.ToString()
        };
    }

    private InvoiceViewModel BuildFromStay(Stay stay)
    {
        var checkout = stay.CheckOutDate?.Date ?? DateTime.UtcNow.Date;
        var nights = Math.Max(1, (checkout - stay.CheckInDate.Date).Days);
        var rate = stay.Room?.PricePerNight ?? 0m;
        var subtotal = nights * rate;
        var tax = subtotal * TaxRate;

        return new InvoiceViewModel
        {
            InvoiceNumber = BuildInvoiceNumber("STAY", stay.Id),
            IssuedAt = DateTime.UtcNow,
            ClientName = stay.Client?.FullName ?? "Walk-in",
            ClientEmail = stay.Client?.Email,
            ClientPhone = stay.Client?.Phone,
            RoomNumber = stay.Room?.RoomNumber ?? string.Empty,
            RoomType = stay.Room?.Type.ToString() ?? string.Empty,
            CheckInDate = stay.CheckInDate,
            CheckOutDate = checkout,
            Nights = nights,
            NightlyRate = rate,
            Subtotal = subtotal,
            TaxAmount = tax,
            Total = subtotal + tax,
            ReferenceType = "Stay",
            ReferenceId = stay.Id,
            ReferenceStatus = stay.Status.ToString()
        };
    }

    private static string BuildInvoiceNumber(string prefix, int id)
    {
        return $"INV-{prefix}-{id}-{DateTime.UtcNow:yyyyMMddHHmmss}";
    }
}
