using PrivateEntityApp.Enums;

namespace PrivateEntityApp.DTO;

public class SearchPrivateEntityDto
{
    // Quick search
    public string? QuickSearch { get; set; }
        
    // Detailed search
    public string? FirstName { get; set; }
    public string? LastName { get; set; }
    public string? PersonalNumber { get; set; }
    public Gender? Gender { get; set; }
    public int? CityId { get; set; }
    public DateTime? DateOfBirthFrom { get; set; }
    public DateTime? DateOfBirthTo { get; set; }
        
    // Paging
    public int Page { get; set; } = 1;
    public int PageSize { get; set; } = 10;
}