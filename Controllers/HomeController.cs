using System.Diagnostics;
using EquipmentBorrowing.Data;
using EquipmentBorrowing.Models;
using EquipmentBorrowing.ViewModels;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace EquipmentBorrowing.Controllers;

public class HomeController : Controller
{
    private readonly AppDbContext _db;
    public HomeController(AppDbContext db) => _db = db;

    public async Task<IActionResult> Index()
    {
        var today = DateTime.Today;

        var equipment = _db.Equipment;
        var vm = new DashboardViewModel
        {
            TotalEquipment = await equipment.CountAsync(),
            AvailableCount = await equipment.CountAsync(e => e.Status == EquipmentStatus.Available),
            BorrowedCount = await equipment.CountAsync(e => e.Status == EquipmentStatus.Borrowed),
            MaintenanceCount = await equipment.CountAsync(e => e.Status == EquipmentStatus.UnderMaintenance),
            OverdueCount = await _db.BorrowRecords.CountAsync(r => r.DateReturned == null && r.DueDate < today),
        };

        vm.OverdueRecords = await _db.BorrowRecords
            .Include(r => r.Equipment)
            .Include(r => r.Borrower)
            .Where(r => r.DateReturned == null && r.DueDate < today)
            .OrderBy(r => r.DueDate)
            .ToListAsync();

        vm.RecentRecords = await _db.BorrowRecords
            .Include(r => r.Equipment)
            .Include(r => r.Borrower)
            .OrderByDescending(r => r.DateBorrowed)
            .ThenByDescending(r => r.Id)
            .Take(5)
            .ToListAsync();

        return View(vm);
    }

    [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
    public IActionResult Error() =>
        View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
}
