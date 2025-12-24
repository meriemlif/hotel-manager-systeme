using System.Diagnostics;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using HotelManagementSystem.Models;
using HotelManagementSystem.Data;

namespace HotelManagementSystem.Controllers;

public class HomeController : Controller
{
    private readonly ILogger<HomeController> _logger;
    private readonly ApplicationDbContext _context;

    public HomeController(ILogger<HomeController> logger, ApplicationDbContext context)
    {
        _logger = logger;
        _context = context;
    }

    public IActionResult Index()
    {
        var rooms = _context.Rooms.OrderByDescending(r => r.Id).Take(5).ToList();
        var clients = _context.Clients.OrderByDescending(c => c.Id).Take(5).ToList();
        var reservations = _context.Reservations
            .Include(r => r.Client)
            .Include(r => r.Room)
            .OrderByDescending(r => r.Id)
            .Take(5)
            .ToList();

        ViewBag.Rooms = rooms;
        ViewBag.Clients = clients;
        ViewBag.Reservations = reservations;
        ViewBag.CountRooms = _context.Rooms.Count();
        ViewBag.CountClients = _context.Clients.Count();
        ViewBag.CountReservations = _context.Reservations.Count();

        return View();
    }

    public IActionResult Privacy()
    {
        return View();
    }

    [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
    public IActionResult Error()
    {
        return View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
    }
}
