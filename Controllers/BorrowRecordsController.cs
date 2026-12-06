using EquipmentBorrowing.Data;
using EquipmentBorrowing.Models;
using EquipmentBorrowing.ViewModels;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;

namespace EquipmentBorrowing.Controllers;

public class BorrowRecordsController : Controller
{
    private readonly AppDbContext _db;
    public BorrowRecordsController(AppDbContext db) => _db = db;

    public async Task<IActionResult> Index(string? filter, string? search, int page = 1)
    {
        filter = string.IsNullOrWhiteSpace(filter) ? "All" : filter;

        var query = _db.BorrowRecords
            .Include(r => r.Equipment)
            .Include(r => r.Borrower)
            .AsQueryable();

        var today = DateTime.Today;
        query = filter switch
        {
            "Active" => query.Where(r => r.DateReturned == null),
            "Overdue" => query.Where(r => r.DateReturned == null && r.DueDate < today),
            "Returned" => query.Where(r => r.DateReturned != null),
            _ => query
        };

        if (!string.IsNullOrWhiteSpace(search))
            query = query.Where(r =>
                (r.Borrower != null && r.Borrower.FullName.Contains(search)) ||
                (r.Equipment != null && r.Equipment.Name.Contains(search)));

        ViewBag.Filter = filter;
        ViewBag.Search = search;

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
                ["filter"] = filter,
                ["search"] = search ?? "",
            },
        };

        var records = await query.OrderByDescending(r => r.DateBorrowed)
            .Skip((page - 1) * pageSize)
            .Take(pageSize)
            .ToListAsync();
        return View(records);
    }

    public async Task<IActionResult> Details(int? id)
    {
        if (id is null) return NotFound();
        var record = await _db.BorrowRecords
            .Include(r => r.Equipment)
            .ThenInclude(e => e!.Category)
            .Include(r => r.Borrower)
            .FirstOrDefaultAsync(r => r.Id == id);
        if (record is null) return NotFound();
        return View(record);
    }

    public async Task<IActionResult> Create(int? equipmentId, int? borrowerId)
    {
        await PopulateDropdowns(equipmentId, borrowerId);
        return View(new BorrowCreateViewModel
        {
            SelectedEquipmentId = equipmentId,
            SelectedBorrowerId = borrowerId,
        });
    }

    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(BorrowCreateViewModel model)
    {
        if (model.SelectedEquipmentId is null)
            ModelState.AddModelError(nameof(model.SelectedEquipmentId), "Please select an equipment item.");
        if (model.SelectedBorrowerId is null)
            ModelState.AddModelError(nameof(model.SelectedBorrowerId), "Please select a borrower.");

        if (model.DueDate < model.DateBorrowed)
            ModelState.AddModelError(nameof(model.DueDate), "Due date must be on or after the borrow date.");

        Equipment? equipment = null;
        if (model.SelectedEquipmentId is not null)
        {
            equipment = await _db.Equipment.FindAsync(model.SelectedEquipmentId);
            if (equipment is null)
                ModelState.AddModelError(nameof(model.SelectedEquipmentId), "Selected equipment does not exist.");
            else if (equipment.Status != EquipmentStatus.Available)
                ModelState.AddModelError(nameof(model.SelectedEquipmentId), $"\"{equipment.Name}\" is not available for borrowing.");
        }

        Borrower? borrower = null;
        if (model.SelectedBorrowerId is not null)
        {
            borrower = await _db.Borrowers.FindAsync(model.SelectedBorrowerId);
            if (borrower is null)
                ModelState.AddModelError(nameof(model.SelectedBorrowerId), "Selected borrower does not exist.");
        }

        if (!ModelState.IsValid)
        {
            await PopulateDropdowns(model.SelectedEquipmentId, model.SelectedBorrowerId);
            return View(model);
        }

        await using var transaction = await _db.Database.BeginTransactionAsync();
        try
        {
            var claimed = await _db.Equipment
                .Where(e => e.Id == equipment!.Id && e.Status == EquipmentStatus.Available)
                .ExecuteUpdateAsync(s => s.SetProperty(e => e.Status, EquipmentStatus.Borrowed));
            if (claimed != 1)
            {
                await transaction.RollbackAsync();
                ModelState.AddModelError(nameof(model.SelectedEquipmentId),
                    "This equipment was just borrowed by someone else.");
                await PopulateDropdowns(model.SelectedEquipmentId, model.SelectedBorrowerId);
                return View(model);
            }

            var activeCount = await _db.BorrowRecords
                .CountAsync(r => r.BorrowerId == borrower!.Id && r.DateReturned == null);
            if (activeCount >= 3)
            {
                await transaction.RollbackAsync();
                ModelState.AddModelError(nameof(model.SelectedBorrowerId),
                    $"{borrower!.FullName} already has 3 active borrows and cannot borrow more items.");
                await PopulateDropdowns(model.SelectedEquipmentId, model.SelectedBorrowerId);
                return View(model);
            }

            _db.BorrowRecords.Add(new BorrowRecord
            {
                EquipmentId = equipment!.Id,
                BorrowerId = borrower!.Id,
                DateBorrowed = model.DateBorrowed,
                DueDate = model.DueDate,
            });
            await _db.SaveChangesAsync();
            await transaction.CommitAsync();
        }
        catch (DbUpdateException)
        {
            await transaction.RollbackAsync();
            TempData["Error"] = "Unable to save the borrow record. Please try again.";
            return RedirectToAction(nameof(Index));
        }

        TempData["Success"] = $"\"{equipment!.Name}\" has been borrowed successfully.";
        return RedirectToAction(nameof(Index));
    }

    public async Task<IActionResult> Return(int? id)
    {
        if (id is null) return NotFound();
        var record = await _db.BorrowRecords
            .Include(r => r.Equipment)
            .Include(r => r.Borrower)
            .FirstOrDefaultAsync(r => r.Id == id);
        if (record is null) return NotFound();
        if (record.DateReturned is not null)
        {
            TempData["Error"] = "This record has already been returned.";
            return RedirectToAction(nameof(Details), new { id });
        }
        ViewBag.RecordInfo = $"{record.Equipment?.Name} — {record.Borrower?.FullName}";
        return View(new ReturnViewModel { Id = record.Id });
    }

    [HttpPost, ActionName("Return"), ValidateAntiForgeryToken]
    public async Task<IActionResult> ReturnConfirmed(int id, ReturnViewModel model)
    {
        if (id != model.Id) return NotFound();

        var record = await _db.BorrowRecords
            .Include(r => r.Equipment)
            .FirstOrDefaultAsync(r => r.Id == id);
        if (record is null) return NotFound();

        if (record.DateReturned is not null)
        {
            TempData["Error"] = "This record has already been returned.";
            return RedirectToAction(nameof(Details), new { id });
        }

        if (!ModelState.IsValid)
        {
            ViewBag.RecordInfo = await _db.BorrowRecords
                .Where(r => r.Id == id)
                .Select(r => $"{r.Equipment!.Name} — {r.Borrower!.FullName}")
                .FirstOrDefaultAsync();
            return View("Return", model);
        }

        await using var transaction = await _db.Database.BeginTransactionAsync();
        try
        {
            var claimed = await _db.BorrowRecords
                .Where(r => r.Id == id && r.DateReturned == null)
                .ExecuteUpdateAsync(s => s
                    .SetProperty(r => r.DateReturned, DateTime.Today)
                    .SetProperty(r => r.ConditionOnReturn, (EquipmentCondition?)model.ConditionOnReturn)
                    .SetProperty(r => r.Remarks, model.Remarks));
            if (claimed != 1)
            {
                await transaction.RollbackAsync();
                TempData["Error"] = "This record has already been returned.";
                return RedirectToAction(nameof(Details), new { id });
            }

            var equipment = record.Equipment;
            if (equipment is not null)
            {
                if (model.ConditionOnReturn == EquipmentCondition.Damaged)
                {
                    equipment.Status = EquipmentStatus.UnderMaintenance;
                    equipment.Condition = EquipmentCondition.Damaged;
                }
                else
                {
                    equipment.Status = EquipmentStatus.Available;
                    equipment.Condition = model.ConditionOnReturn;
                }
            }

            await _db.SaveChangesAsync();
            await transaction.CommitAsync();
        }
        catch (DbUpdateException)
        {
            await transaction.RollbackAsync();
            TempData["Error"] = "Unable to save the return. Please try again.";
            return RedirectToAction(nameof(Details), new { id });
        }

        TempData["Success"] = "Item returned successfully.";
        return RedirectToAction(nameof(Details), new { id });
    }

    private async Task PopulateDropdowns(int? equipmentId, int? borrowerId)
    {
        ViewBag.Equipment = new SelectList(
            await _db.Equipment
                .Where(e => e.Status == EquipmentStatus.Available)
                .OrderBy(e => e.Name)
                .Select(e => new { e.Id, Text = $"{e.Name} ({e.AssetTag})" })
                .ToListAsync(),
            "Id", "Text", equipmentId);

        ViewBag.EquipmentInfo = await _db.Equipment
            .Where(e => e.Status == EquipmentStatus.Available)
            .OrderBy(e => e.Name)
            .Select(e => new { e.Id, Info = $"{e.Category!.Name} · {e.Condition}" })
            .ToDictionaryAsync(x => x.Id, x => x.Info);

        ViewBag.Borrowers = new SelectList(
            await _db.Borrowers
                .OrderBy(b => b.FullName)
                .Select(b => new { b.Id, Text = $"{b.FullName} ({b.IdNumber})" })
                .ToListAsync(),
            "Id", "Text", borrowerId);
    }
}
