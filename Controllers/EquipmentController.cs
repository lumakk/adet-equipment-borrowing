using EquipmentBorrowing.Data;
using EquipmentBorrowing.Models;
using EquipmentBorrowing.ViewModels;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;

namespace EquipmentBorrowing.Controllers;

public class EquipmentController : Controller
{
    private readonly AppDbContext _db;
    public EquipmentController(AppDbContext db) => _db = db;

    public async Task<IActionResult> Index(string? search, int? categoryId, EquipmentStatus? status, int page = 1)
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

        const int pageSize = 10;
        var total = await query.CountAsync();
        var totalPages = Math.Max(1, (int)Math.Ceiling(total / (double)pageSize));
        page = Math.Clamp(page, 1, totalPages);

        ViewBag.Pagination = new PaginationViewModel
        {
            Page = page,
            TotalPages = totalPages,
            RouteValues = new Dictionary<string, string>
            {
                ["search"] = search ?? "",
                ["categoryId"] = categoryId?.ToString() ?? "",
                ["status"] = status?.ToString() ?? "",
            },
        };

        var items = await query.OrderBy(e => e.Name)
            .Skip((page - 1) * pageSize)
            .Take(pageSize)
            .ToListAsync();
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
    public async Task<IActionResult> Create(
        [Bind("Name,AssetTag,CategoryId,Description,Condition,Status,DateAcquired")] Equipment equipment)
    {
        if (await _db.Equipment.AnyAsync(e => e.AssetTag.ToLower() == equipment.AssetTag.ToLower()))
            ModelState.AddModelError(nameof(Equipment.AssetTag), "An equipment with this asset tag already exists.");

        if (!await _db.Categories.AnyAsync(c => c.Id == equipment.CategoryId))
            ModelState.AddModelError(nameof(Equipment.CategoryId), "The selected category does not exist.");

        if (equipment.Status == EquipmentStatus.Borrowed)
            ModelState.AddModelError(nameof(Equipment.Status),
                "Status cannot be set to Borrowed manually. It is set automatically when the item is borrowed.");

        if (!ModelState.IsValid)
        {
            await PopulateCategories(equipment.CategoryId);
            return View(equipment);
        }

        try
        {
            _db.Equipment.Add(equipment);
            await _db.SaveChangesAsync();
        }
        catch (DbUpdateException)
        {
            ModelState.AddModelError(nameof(Equipment.AssetTag), "An equipment with this asset tag already exists.");
            await PopulateCategories(equipment.CategoryId);
            return View(equipment);
        }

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
    public async Task<IActionResult> Edit(int id,
        [Bind("Name,AssetTag,CategoryId,Description,Condition,Status,DateAcquired")] Equipment equipment)
    {
        equipment.Id = id;

        var existing = await _db.Equipment.FindAsync(id);
        if (existing is null) return NotFound();

        if (await _db.Equipment.AnyAsync(e => e.Id != id && e.AssetTag.ToLower() == equipment.AssetTag.ToLower()))
            ModelState.AddModelError(nameof(Equipment.AssetTag), "An equipment with this asset tag already exists.");

        if (!await _db.Categories.AnyAsync(c => c.Id == equipment.CategoryId))
            ModelState.AddModelError(nameof(Equipment.CategoryId), "The selected category does not exist.");

        if (existing.Status == EquipmentStatus.Borrowed && equipment.Status != EquipmentStatus.Borrowed)
            ModelState.AddModelError(nameof(Equipment.Status), "Equipment that is currently borrowed cannot be set to a different status manually. Return it first.");
        else if (existing.Status != EquipmentStatus.Borrowed && equipment.Status == EquipmentStatus.Borrowed)
            ModelState.AddModelError(nameof(Equipment.Status),
                "Status cannot be set to Borrowed manually. It is set automatically when the item is borrowed.");

        if (!ModelState.IsValid)
        {
            await PopulateCategories(equipment.CategoryId);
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

        try
        {
            await _db.SaveChangesAsync();
        }
        catch (DbUpdateException)
        {
            ModelState.AddModelError(nameof(Equipment.AssetTag), "An equipment with this asset tag already exists.");
            await PopulateCategories(equipment.CategoryId);
            ViewBag.IsBorrowed = existing.Status == EquipmentStatus.Borrowed;
            return View(equipment);
        }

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

        if (await _db.BorrowRecords.AnyAsync(r => r.EquipmentId == id))
        {
            var count = await _db.BorrowRecords.CountAsync(r => r.EquipmentId == id);
            TempData["Error"] = $"Cannot delete \"{equipment.Name}\" because it has {count} borrow record(s).";
            return RedirectToAction(nameof(Delete), new { id });
        }

        try
        {
            _db.Equipment.Remove(equipment);
            await _db.SaveChangesAsync();
        }
        catch (DbUpdateException)
        {
            TempData["Error"] = $"Cannot delete \"{equipment.Name}\" because it has borrow record(s).";
            return RedirectToAction(nameof(Delete), new { id });
        }

        TempData["Success"] = "Equipment deleted successfully.";
        return RedirectToAction(nameof(Index));
    }

    private async Task PopulateCategories(int? selectedId)
    {
        ViewBag.Categories = new SelectList(
            await _db.Categories.OrderBy(c => c.Name).ToListAsync(), "Id", "Name", selectedId);
    }
}
