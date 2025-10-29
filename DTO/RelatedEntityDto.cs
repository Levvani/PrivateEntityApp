using PrivateEntityApp.Enums;

namespace PrivateEntityApp.DTO;

public class RelatedEntityDto
{
    public RelationType RelationType { get; set; }
    public int RelatedEntityId { get; set; }
}