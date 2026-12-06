using System.ComponentModel.DataAnnotations;

namespace EquipmentBorrowing.Models;

public class Category
{
    public int Id { get; set; }

    [Required, StringLength(100)]
    public string Name { get; set; } = string.Empty;

    [StringLength(300)]
    public string? Description { get; set; }

    public List<Equipment> Equipment { get; set; } = new();
}
