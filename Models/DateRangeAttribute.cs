using System.ComponentModel.DataAnnotations;

namespace EquipmentBorrowing.Models;

[AttributeUsage(AttributeTargets.Property)]
public class DateRangeAttribute : ValidationAttribute
{
    protected override ValidationResult? IsValid(object? value, ValidationContext validationContext)
    {
        if (value is DateTime date)
        {
            var min = new DateTime(2000, 1, 1);
            var max = DateTime.Today.AddYears(10);
            if (date < min || date > max)
                return new ValidationResult($"Date must be between {min:yyyy-MM-dd} and {max:yyyy-MM-dd}.");
        }
        return ValidationResult.Success;
    }
}
