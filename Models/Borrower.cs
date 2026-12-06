using System.ComponentModel.DataAnnotations;

namespace EquipmentBorrowing.Models;

public class Borrower
{
    public int Id { get; set; }

    [Required, StringLength(150)]
    [Display(Name = "Full Name")]
    public string FullName { get; set; } = string.Empty;

    [Required, StringLength(50)]
    [Display(Name = "ID Number")]
    public string IdNumber { get; set; } = string.Empty;

    public BorrowerType BorrowerType { get; set; } = BorrowerType.Student;

    [Required, EmailAddress, StringLength(254)]
    public string Email { get; set; } = string.Empty;

    [StringLength(30)]
    [Display(Name = "Contact Number")]
    public string? ContactNumber { get; set; }

    [StringLength(100)]
    public string? Department { get; set; }

    public List<BorrowRecord> BorrowRecords { get; set; } = new();
}
