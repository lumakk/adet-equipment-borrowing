using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace EquipmentBorrowing.Models;

public class BorrowRecord
{
    public int Id { get; set; }

    public int EquipmentId { get; set; }
    public Equipment? Equipment { get; set; }

    public int BorrowerId { get; set; }
    public Borrower? Borrower { get; set; }

    [DataType(DataType.Date)]
    [Display(Name = "Date Borrowed")]
    public DateTime DateBorrowed { get; set; } = DateTime.Today;

    [DataType(DataType.Date)]
    [Display(Name = "Due Date")]
    public DateTime DueDate { get; set; } = DateTime.Today;

    [DataType(DataType.Date)]
    [Display(Name = "Date Returned")]
    public DateTime? DateReturned { get; set; }

    [Display(Name = "Condition on Return")]
    public EquipmentCondition? ConditionOnReturn { get; set; }

    [StringLength(300)]
    public string? Remarks { get; set; }

    [NotMapped, Display(Name = "Overdue")]
    public bool IsOverdue => DateReturned is null && DueDate < DateTime.Today;

    [NotMapped]
    public string DisplayStatus => DateReturned is not null
        ? "Returned"
        : IsOverdue ? "Overdue" : "Borrowed";
}
