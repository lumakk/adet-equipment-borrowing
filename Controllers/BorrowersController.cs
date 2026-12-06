using EquipmentBorrowing.Data;
using EquipmentBorrowing.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace EquipmentBorrowing.Controllers;

public class BorrowersController : Controller
{
    private readonly AppDbContext _db;
    public BorrowersController(AppDbContext db) => _db = db;

    public async Task<IActionResult> Index(string? search)
    {
        var query = _db.Borrowers.AsQueryable();

        if (!string.IsNullOrWhiteSpace(search))
            query = query.Where(b => b.FullName.Contains(search) || b.IdNumber.Contains(search));

        ViewBag.Search = search;
        return View(await query.OrderBy(b => b.FullName).ToListAsync());
    }

    public async Task<IActionResult> Details(int? id)
    {
        if (id is null) return NotFound();
        var borrower = await _db.Borrowers
            .Include(b => b.BorrowRecords)
                .ThenInclude(r => r.Equipment)
            .FirstOrDefaultAsync(b => b.Id == id);
        if (borrower is null) return NotFound();
        return View(borrower);
    }

    public IActionResult Create() => View();

    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(Borrower borrower)
    {
        if (await _db.Borrowers.AnyAsync(b => b.IdNumber == borrower.IdNumber))
            ModelState.AddModelError(nameof(Borrower.IdNumber), "A borrower with this ID number already exists.");

        if (!ModelState.IsValid) return View(borrower);

        _db.Borrowers.Add(borrower);
        await _db.SaveChangesAsync();
        TempData["Success"] = "Borrower created successfully.";
        return RedirectToAction(nameof(Index));
    }

    public async Task<IActionResult> Edit(int? id)
    {
        if (id is null) return NotFound();
        var borrower = await _db.Borrowers.FindAsync(id);
        if (borrower is null) return NotFound();
        return View(borrower);
    }

    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(int id, Borrower borrower)
    {
        if (id != borrower.Id) return NotFound();

        if (await _db.Borrowers.AnyAsync(b => b.IdNumber == borrower.IdNumber && b.Id != id))
            ModelState.AddModelError(nameof(Borrower.IdNumber), "A borrower with this ID number already exists.");

        if (!ModelState.IsValid) return View(borrower);

        var existing = await _db.Borrowers.FindAsync(id);
        if (existing is null) return NotFound();

        existing.FullName = borrower.FullName;
        existing.IdNumber = borrower.IdNumber;
        existing.BorrowerType = borrower.BorrowerType;
        existing.Email = borrower.Email;
        existing.ContactNumber = borrower.ContactNumber;
        existing.Department = borrower.Department;
        await _db.SaveChangesAsync();
        TempData["Success"] = "Borrower updated successfully.";
        return RedirectToAction(nameof(Index));
    }

    public async Task<IActionResult> Delete(int? id)
    {
        if (id is null) return NotFound();
        var borrower = await _db.Borrowers
            .Include(b => b.BorrowRecords)
            .FirstOrDefaultAsync(b => b.Id == id);
        if (borrower is null) return NotFound();
        return View(borrower);
    }

    [HttpPost, ActionName("Delete"), ValidateAntiForgeryToken]
    public async Task<IActionResult> DeleteConfirmed(int id)
    {
        var borrower = await _db.Borrowers
            .Include(b => b.BorrowRecords)
            .FirstOrDefaultAsync(b => b.Id == id);
        if (borrower is null) return NotFound();

        if (borrower.BorrowRecords.Any())
        {
            TempData["Error"] = $"Cannot delete \"{borrower.FullName}\" because they have {borrower.BorrowRecords.Count} borrow record(s).";
            return RedirectToAction(nameof(Delete), new { id });
        }

        _db.Borrowers.Remove(borrower);
        await _db.SaveChangesAsync();
        TempData["Success"] = "Borrower deleted successfully.";
        return RedirectToAction(nameof(Index));
    }
}
