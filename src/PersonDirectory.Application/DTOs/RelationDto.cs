using PersonDirectory.Domain.Enums;

namespace PersonDirectory.Application.DTOs;

public class RelationDto
{
    public int RelatedPersonId { get; set; }
    public RelationType RelationType { get; set; }
    public string? RelatedPersonFullName { get; set; }
}