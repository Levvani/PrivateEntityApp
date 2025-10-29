using PrivateEntityApp.Enums;

namespace PrivateEntityApp.Models;

public class PrivateEntity
{
    public int Id { get; set; }
    public string FirstName { get; set; } = string.Empty;
    public string LastName { get; set; } = string.Empty;
    public Gender Gender { get; set; }
    public string PersonalNumber { get; set; } = string.Empty;
    public DateTime DateOfBirth { get; set; }
    public string? ImagePath { get; set; } 
    
    //Foreign keys
    public int CityId { get; set; }
    public City City { get; set; } = null!;
    
    //Navigation properties
    public ICollection<PhoneNumber> PhoneNumbers { get; set; } = new List<PhoneNumber>();
    public ICollection<RelatedEntity> RelatedEntities { get; set; } = new List<RelatedEntity>();
}