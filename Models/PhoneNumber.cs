using PrivateEntityApp.Enums;

namespace PrivateEntityApp.Models;
public class PhoneNumber
{
    public int Id { get; set; }
    public PhoneNumberType Type { get; set; }
    public string Number { get; set; } = string.Empty;
    
    //Foreign keys
    public int PrivateEntityId { get; set; }
    public PrivateEntity PrivateEntity { get; set; } = null!;
}