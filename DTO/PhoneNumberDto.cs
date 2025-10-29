using PrivateEntityApp.Enums;

namespace PrivateEntityApp.DTO;

public class PhoneNumberDto
{
    public PhoneNumberType Type { get; set; }
    public string Number { get; set; } = string.Empty;
}