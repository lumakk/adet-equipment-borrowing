namespace EquipmentBorrowing.ViewModels;

public class PaginationViewModel
{
    public int Page { get; set; } = 1;
    public int TotalPages { get; set; } = 1;
    public Dictionary<string, string> RouteValues { get; set; } = new();
}
