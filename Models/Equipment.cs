using System.ComponentModel.DataAnnotations;

namespace EquipmentBorrowing.Models;

public class Equipment
{
    public int Id { get; set; }

    [Required, StringLength(150)]
    public string Name { get; set; } = string.Empty;

    [Required, StringLength(50)]
    [Display(Name = "Asset Tag")]
    public string AssetTag { get; set; } = string.Empty;

    public int CategoryId { get; set; }
    public Category? Category { get; set; }

    [StringLength(1000)]
    public string? Description { get; set; }

    public EquipmentCondition Condition { get; set; } = EquipmentCondition.Good;

    public EquipmentStatus Status { get; set; } = EquipmentStatus.Available;

    [DataType(DataType.Date)]
    [Display(Name = "Date Acquired")]
    [DateRange]
    public DateTime DateAcquired { get; set; } = DateTime.Today;

    public List<BorrowRecord> BorrowRecords { get; set; } = new();
}
