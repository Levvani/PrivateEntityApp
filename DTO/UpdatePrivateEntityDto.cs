using PrivateEntityApp.Enums;

namespace PrivateEntityApp.DTO;

public class UpdatePrivateEntityDto
{
    public string FirstName { get; set; } = string.Empty;
    public string LastName { get; set; } = string.Empty;
    public Gender Gender { get; set; }
    public string PersonalNumber { get; set; } = string.Empty;
    public DateTime DateOfBirth { get; set; }
    public int CityId { get; set; }
    public List<PhoneNumberDto> PhoneNumbers { get; set; } = new();
}