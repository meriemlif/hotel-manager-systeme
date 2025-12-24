using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using HotelManagementSystem.Data;
using HotelManagementSystem.Models;

namespace HotelManagementSystem.Controllers;

[Authorize(Roles = "Admin")]
public class StaffController : Controller
{
    private readonly ApplicationDbContext _context;

    public StaffController(ApplicationDbContext context)
    {
        _context = context;
    }

    // GET: Staff
    public async Task<IActionResult> Index(string search, StaffRole? role)
    {
        var query = _context.Staffs.AsQueryable();

        if (!string.IsNullOrEmpty(search))
        {
            query = query.Where(s => s.FullName.Contains(search) || s.Email.Contains(search));
        }

        if (role.HasValue)
        {
            query = query.Where(s => s.Role == role.Value);
        }

        var list = await query.OrderBy(s => s.FullName).ToListAsync();
        ViewBag.Search = search;
        ViewBag.SelectedRole = role;
        return View(list);
    }

    // GET: Staff/Details/5
    public async Task<IActionResult> Details(int? id)
    {
        if (id == null) return NotFound();

        var staff = await _context.Staffs.FirstOrDefaultAsync(s => s.Id == id);
        if (staff == null) return NotFound();

        return View(staff);
    }

    // GET: Staff/Create
    public IActionResult Create()
    {
        return View();
    }

    // POST: Staff/Create
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(Staff staff)
    {
        if (!ModelState.IsValid) return View(staff);

        _context.Add(staff);
        await _context.SaveChangesAsync();
        TempData["SuccessMessage"] = "Le membre du personnel a été créé avec succès.";
        return RedirectToAction(nameof(Index));
    }

    // GET: Staff/Edit/5
    public async Task<IActionResult> Edit(int? id)
    {
        if (id == null) return NotFound();

        var staff = await _context.Staffs.FindAsync(id);
        if (staff == null) return NotFound();

        return View(staff);
    }

    // POST: Staff/Edit/5
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(int id, Staff staff)
    {
        if (id != staff.Id) return NotFound();

        if (!ModelState.IsValid) return View(staff);

        try
        {
            _context.Update(staff);
            await _context.SaveChangesAsync();
            TempData["SuccessMessage"] = "Les modifications ont été enregistrées.";
        }
        catch (DbUpdateConcurrencyException)
        {
            if (!StaffExists(staff.Id)) return NotFound();
            throw;
        }

        return RedirectToAction(nameof(Index));
    }

    // GET: Staff/Delete/5
    public async Task<IActionResult> Delete(int? id)
    {
        if (id == null) return NotFound();

        var staff = await _context.Staffs.FirstOrDefaultAsync(s => s.Id == id);
        if (staff == null) return NotFound();

        return View(staff);
    }

    // POST: Staff/Delete/5
    [HttpPost, ActionName("Delete")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> DeleteConfirmed(int id)
    {
        var staff = await _context.Staffs.FindAsync(id);
        if (staff != null)
        {
            _context.Staffs.Remove(staff);
            await _context.SaveChangesAsync();
            TempData["SuccessMessage"] = "Le membre du personnel a été supprimé.";
        }
        return RedirectToAction(nameof(Index));
    }

    private bool StaffExists(int id) => _context.Staffs.Any(e => e.Id == id);
}