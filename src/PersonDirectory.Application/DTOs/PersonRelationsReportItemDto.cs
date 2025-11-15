namespace PersonDirectory.Application.DTOs;

public class RelationCountDto
{
    public string? RelationType { get; set; }
    public int Count { get; set; }
}

public class PersonRelationsReportItemDto
{
    public int PersonId { get; set; }
    public string? FullName { get; set; }
    public List<RelationCountDto>? Relations { get; set; }
}