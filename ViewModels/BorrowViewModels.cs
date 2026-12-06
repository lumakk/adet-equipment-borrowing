using System.ComponentModel.DataAnnotations;
using EquipmentBorrowing.Models;

namespace EquipmentBorrowing.ViewModels;

public class BorrowCreateViewModel
{
    public int EquipmentId { get; set; }

    [Display(Name = "Equipment")]
    public int? SelectedEquipmentId { get; set; }

    public int BorrowerId { get; set; }

    [Display(Name = "Borrower")]
    public int? SelectedBorrowerId { get; set; }

    [DataType(DataType.Date)]
    [Display(Name = "Date Borrowed")]
    [DateRange]
    public DateTime DateBorrowed { get; set; } = DateTime.Today;

    [DataType(DataType.Date)]
    [Display(Name = "Due Date")]
    [DateRange]
    public DateTime DueDate { get; set; } = DateTime.Today.AddDays(7);
}

public class ReturnViewModel
{
    public int Id { get; set; }

    [Display(Name = "Condition on Return")]
    public EquipmentCondition ConditionOnReturn { get; set; } = EquipmentCondition.Good;

    [StringLength(300)]
    public string? Remarks { get; set; }
}
