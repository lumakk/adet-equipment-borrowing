using EquipmentBorrowing.Models;

namespace EquipmentBorrowing.ViewModels;

public class DashboardViewModel
{
    public int TotalEquipment { get; set; }
    public int AvailableCount { get; set; }
    public int BorrowedCount { get; set; }
    public int MaintenanceCount { get; set; }
    public int OverdueCount { get; set; }

    public List<BorrowRecord> OverdueRecords { get; set; } = new();
    public List<BorrowRecord> RecentRecords { get; set; } = new();
}
