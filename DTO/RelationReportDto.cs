using PrivateEntityApp.Enums;

namespace PrivateEntityApp.DTO;

public class RelationReportDto
{
    public int PrivateEntityId { get; set; }
    public string FirstName { get; set; } = string.Empty;
    public string LastName { get; set; } = string.Empty;
    public List<RelationshipCountDto> RelationshipCounts { get; set; } = new();
}
public class RelationshipCountDto
{
    public RelationType RelationshipType { get; set; }
    public int Count { get; set; }
}