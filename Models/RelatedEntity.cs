using PrivateEntityApp.Enums;

namespace PrivateEntityApp.Models;

public class RelatedEntity
{
    public int Id { get; set; }
    
    public RelationType RelationType { get; set; }
    
    //Foreign keys
    public int PrivateEntityId { get; set; }
    public PrivateEntity PrivateEntity { get; set; } = null!;
    public int RelatedEntityId { get; set; }
}