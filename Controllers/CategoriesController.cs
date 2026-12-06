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
    public async Task<IActionResult> Create([Bind("Name,Description")] Category category)
    {
        if (await _db.Categories.AnyAsync(c => c.Name.ToLower() == category.Name.ToLower()))
            ModelState.AddModelError(nameof(Category.Name), "A category with this name already exists.");

        if (!ModelState.IsValid) return View(category);

        try
        {
            _db.Categories.Add(category);
            await _db.SaveChangesAsync();
        }
        catch (DbUpdateException)
        {
            ModelState.AddModelError(nameof(Category.Name), "A category with this name already exists.");
            return View(category);
        }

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
    public async Task<IActionResult> Edit(int id, [Bind("Name,Description")] Category category)
    {
        category.Id = id;

        if (await _db.Categories.AnyAsync(c => c.Id != id && c.Name.ToLower() == category.Name.ToLower()))
            ModelState.AddModelError(nameof(Category.Name), "A category with this name already exists.");

        if (!ModelState.IsValid) return View(category);

        var existing = await _db.Categories.FindAsync(id);
        if (existing is null) return NotFound();

        existing.Name = category.Name;
        existing.Description = category.Description;

        try
        {
            await _db.SaveChangesAsync();
        }
        catch (DbUpdateException)
        {
            ModelState.AddModelError(nameof(Category.Name), "A category with this name already exists.");
            return View(category);
        }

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

        if (await _db.Equipment.AnyAsync(e => e.CategoryId == id))
        {
            var count = await _db.Equipment.CountAsync(e => e.CategoryId == id);
            TempData["Error"] = $"Cannot delete \"{category.Name}\" because it still has {count} equipment item(s). Move or delete them first.";
            return RedirectToAction(nameof(Delete), new { id });
        }

        try
        {
            _db.Categories.Remove(category);
            await _db.SaveChangesAsync();
        }
        catch (DbUpdateException)
        {
            TempData["Error"] = $"Cannot delete \"{category.Name}\" because it still has equipment. Move or delete them first.";
            return RedirectToAction(nameof(Delete), new { id });
        }

        TempData["Success"] = "Category deleted successfully.";
        return RedirectToAction(nameof(Index));
    }
}
