using EquipmentBorrowing.Data;
using EquipmentBorrowing.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;

namespace EquipmentBorrowing.Controllers;

public class EquipmentController : Controller
{
    private readonly AppDbContext _db;
    public EquipmentController(AppDbContext db) => _db = db;

    public async Task<IActionResult> Index(string? search, int? categoryId, EquipmentStatus? status)
    {
        var query = _db.Equipment.Include(e => e.Category).AsQueryable();

        if (!string.IsNullOrWhiteSpace(search))
            query = query.Where(e => e.Name.Contains(search) || e.AssetTag.Contains(search));
        if (categoryId is not null)
            query = query.Where(e => e.CategoryId == categoryId);
        if (status is not null)
            query = query.Where(e => e.Status == status);

        ViewBag.Search = search;
        ViewBag.CategoryId = categoryId;
        ViewBag.Status = status;
        ViewBag.Categories = new SelectList(await _db.Categories.OrderBy(c => c.Name).ToListAsync(), "Id", "Name", categoryId);

        var items = await query.OrderBy(e => e.Name).ToListAsync();
        return View(items);
    }

    public async Task<IActionResult> Details(int? id)
    {
        if (id is null) return NotFound();
        var equipment = await _db.Equipment
            .Include(e => e.Category)
            .Include(e => e.BorrowRecords)
                .ThenInclude(r => r.Borrower)
            .FirstOrDefaultAsync(e => e.Id == id);
        if (equipment is null) return NotFound();
        return View(equipment);
    }

    public async Task<IActionResult> Create()
    {
        ViewBag.Categories = new SelectList(await _db.Categories.OrderBy(c => c.Name).ToListAsync(), "Id", "Name");
        return View();
    }

    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(Equipment equipment)
    {
        if (await _db.Equipment.AnyAsync(e => e.AssetTag == equipment.AssetTag))
            ModelState.AddModelError(nameof(Equipment.AssetTag), "An equipment with this asset tag already exists.");

        if (!ModelState.IsValid)
        {
            ViewBag.Categories = new SelectList(await _db.Categories.OrderBy(c => c.Name).ToListAsync(), "Id", "Name", equipment.CategoryId);
            return View(equipment);
        }

        _db.Equipment.Add(equipment);
        await _db.SaveChangesAsync();
        TempData["Success"] = "Equipment created successfully.";
        return RedirectToAction(nameof(Index));
    }

    public async Task<IActionResult> Edit(int? id)
    {
        if (id is null) return NotFound();
        var equipment = await _db.Equipment.FindAsync(id);
        if (equipment is null) return NotFound();

        ViewBag.Categories = new SelectList(await _db.Categories.OrderBy(c => c.Name).ToListAsync(), "Id", "Name", equipment.CategoryId);
        ViewBag.IsBorrowed = equipment.Status == EquipmentStatus.Borrowed;
        return View(equipment);
    }

    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(int id, Equipment equipment)
    {
        if (id != equipment.Id) return NotFound();

        if (await _db.Equipment.AnyAsync(e => e.AssetTag == equipment.AssetTag && e.Id != id))
            ModelState.AddModelError(nameof(Equipment.AssetTag), "An equipment with this asset tag already exists.");

        var existing = await _db.Equipment.FindAsync(id);
        if (existing is null) return NotFound();

        if (existing.Status == EquipmentStatus.Borrowed && equipment.Status != EquipmentStatus.Borrowed)
            ModelState.AddModelError(nameof(Equipment.Status), "Equipment that is currently borrowed cannot be set to a different status manually. Return it first.");

        if (!ModelState.IsValid)
        {
            ViewBag.Categories = new SelectList(await _db.Categories.OrderBy(c => c.Name).ToListAsync(), "Id", "Name", equipment.CategoryId);
            ViewBag.IsBorrowed = existing.Status == EquipmentStatus.Borrowed;
            return View(equipment);
        }

        existing.Name = equipment.Name;
        existing.AssetTag = equipment.AssetTag;
        existing.CategoryId = equipment.CategoryId;
        existing.Description = equipment.Description;
        existing.Condition = equipment.Condition;
        existing.Status = equipment.Status;
        existing.DateAcquired = equipment.DateAcquired;
        await _db.SaveChangesAsync();
        TempData["Success"] = "Equipment updated successfully.";
        return RedirectToAction(nameof(Index));
    }

    public async Task<IActionResult> Delete(int? id)
    {
        if (id is null) return NotFound();
        var equipment = await _db.Equipment
            .Include(e => e.Category)
            .Include(e => e.BorrowRecords)
            .FirstOrDefaultAsync(e => e.Id == id);
        if (equipment is null) return NotFound();
        return View(equipment);
    }

    [HttpPost, ActionName("Delete"), ValidateAntiForgeryToken]
    public async Task<IActionResult> DeleteConfirmed(int id)
    {
        var equipment = await _db.Equipment
            .Include(e => e.BorrowRecords)
            .FirstOrDefaultAsync(e => e.Id == id);
        if (equipment is null) return NotFound();

        if (equipment.BorrowRecords.Any())
        {
            TempData["Error"] = $"Cannot delete \"{equipment.Name}\" because it has {equipment.BorrowRecords.Count} borrow record(s).";
            return RedirectToAction(nameof(Delete), new { id });
        }

        _db.Equipment.Remove(equipment);
        await _db.SaveChangesAsync();
        TempData["Success"] = "Equipment deleted successfully.";
        return RedirectToAction(nameof(Index));
    }
}
