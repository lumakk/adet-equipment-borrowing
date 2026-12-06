using EquipmentBorrowing.Data;
using EquipmentBorrowing.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace EquipmentBorrowing.Controllers;

public class BorrowersController : Controller
{
    private readonly AppDbContext _db;
    public BorrowersController(AppDbContext db) => _db = db;

    public async Task<IActionResult> Index(string? search, int page = 1)
    {
        var query = _db.Borrowers.AsQueryable();

        if (!string.IsNullOrWhiteSpace(search))
            query = query.Where(b => b.FullName.Contains(search) || b.IdNumber.Contains(search));

        ViewBag.Search = search;

        const int pageSize = 10;
        var total = await query.CountAsync();
        var totalPages = Math.Max(1, (int)Math.Ceiling(total / (double)pageSize));
        page = Math.Clamp(page, 1, totalPages);

        ViewBag.Pagination = new ViewModels.PaginationViewModel
        {
            Page = page,
            TotalPages = totalPages,
            RouteValues = new Dictionary<string, string> { ["search"] = search ?? "" },
        };

        var items = await query.OrderBy(b => b.FullName)
            .Skip((page - 1) * pageSize)
            .Take(pageSize)
            .ToListAsync();
        return View(items);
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
    public async Task<IActionResult> Create(
        [Bind("FullName,IdNumber,BorrowerType,Email,ContactNumber,Department")] Borrower borrower)
    {
        if (await _db.Borrowers.AnyAsync(b => b.IdNumber.ToLower() == borrower.IdNumber.ToLower()))
            ModelState.AddModelError(nameof(Borrower.IdNumber), "A borrower with this ID number already exists.");

        if (!ModelState.IsValid) return View(borrower);

        try
        {
            _db.Borrowers.Add(borrower);
            await _db.SaveChangesAsync();
        }
        catch (DbUpdateException)
        {
            ModelState.AddModelError(nameof(Borrower.IdNumber), "A borrower with this ID number already exists.");
            return View(borrower);
        }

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
    public async Task<IActionResult> Edit(int id,
        [Bind("FullName,IdNumber,BorrowerType,Email,ContactNumber,Department")] Borrower borrower)
    {
        borrower.Id = id;

        if (await _db.Borrowers.AnyAsync(b => b.Id != id && b.IdNumber.ToLower() == borrower.IdNumber.ToLower()))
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

        try
        {
            await _db.SaveChangesAsync();
        }
        catch (DbUpdateException)
        {
            ModelState.AddModelError(nameof(Borrower.IdNumber), "A borrower with this ID number already exists.");
            return View(borrower);
        }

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

        if (await _db.BorrowRecords.AnyAsync(r => r.BorrowerId == id))
        {
            var count = await _db.BorrowRecords.CountAsync(r => r.BorrowerId == id);
            TempData["Error"] = $"Cannot delete \"{borrower.FullName}\" because they have {count} borrow record(s).";
            return RedirectToAction(nameof(Delete), new { id });
        }

        try
        {
            _db.Borrowers.Remove(borrower);
            await _db.SaveChangesAsync();
        }
        catch (DbUpdateException)
        {
            TempData["Error"] = $"Cannot delete \"{borrower.FullName}\" because they have borrow record(s).";
            return RedirectToAction(nameof(Delete), new { id });
        }

        TempData["Success"] = "Borrower deleted successfully.";
        return RedirectToAction(nameof(Index));
    }
}
