using EquipmentBorrowing.Data;
using EquipmentBorrowing.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace EquipmentBorrowing.Controllers;

public class CategoriesController : Controller
{
    private readonly AppDbContext _db;
    public CategoriesController(AppDbContext db) => _db = db;

    public async Task<IActionResult> Index()
    {
        var categories = await _db.Categories
            .OrderBy(c => c.Name)
            .Select(c => new { Category = c, Count = c.Equipment.Count })
            .ToListAsync();

        ViewBag.Counts = categories.ToDictionary(x => x.Category.Id, x => x.Count);
        return View(categories.Select(x => x.Category).ToList());
    }

    public async Task<IActionResult> Details(int? id)
    {
        if (id is null) return NotFound();
        var category = await _db.Categories
            .Include(c => c.Equipment)
            .FirstOrDefaultAsync(c => c.Id == id);
        if (category is null) return NotFound();
        return View(category);
    }

    public IActionResult Create() => View();

    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(Category category)
    {
        if (await _db.Categories.AnyAsync(c => c.Name == category.Name))
            ModelState.AddModelError(nameof(Category.Name), "A category with this name already exists.");

        if (!ModelState.IsValid) return View(category);

        _db.Categories.Add(category);
        await _db.SaveChangesAsync();
        TempData["Success"] = "Category created successfully.";
        return RedirectToAction(nameof(Index));
    }

    public async Task<IActionResult> Edit(int? id)
    {
        if (id is null) return NotFound();
        var category = await _db.Categories.FindAsync(id);
        if (category is null) return NotFound();
        return View(category);
    }

    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(int id, Category category)
    {
        if (id != category.Id) return NotFound();

        if (await _db.Categories.AnyAsync(c => c.Name == category.Name && c.Id != id))
            ModelState.AddModelError(nameof(Category.Name), "A category with this name already exists.");

        if (!ModelState.IsValid) return View(category);

        var existing = await _db.Categories.FindAsync(id);
        if (existing is null) return NotFound();

        existing.Name = category.Name;
        existing.Description = category.Description;
        await _db.SaveChangesAsync();
        TempData["Success"] = "Category updated successfully.";
        return RedirectToAction(nameof(Index));
    }

    public async Task<IActionResult> Delete(int? id)
    {
        if (id is null) return NotFound();
        var category = await _db.Categories
            .Include(c => c.Equipment)
            .FirstOrDefaultAsync(c => c.Id == id);
        if (category is null) return NotFound();
        return View(category);
    }

    [HttpPost, ActionName("Delete"), ValidateAntiForgeryToken]
    public async Task<IActionResult> DeleteConfirmed(int id)
    {
        var category = await _db.Categories
            .Include(c => c.Equipment)
            .FirstOrDefaultAsync(c => c.Id == id);
        if (category is null) return NotFound();

        if (category.Equipment.Any())
        {
            TempData["Error"] = $"Cannot delete \"{category.Name}\" because it still has {category.Equipment.Count} equipment item(s). Move or delete them first.";
            return RedirectToAction(nameof(Delete), new { id });
        }

        _db.Categories.Remove(category);
        await _db.SaveChangesAsync();
        TempData["Success"] = "Category deleted successfully.";
        return RedirectToAction(nameof(Index));
    }
}
