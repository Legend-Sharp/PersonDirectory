using PersonDirectory.Domain.Enums;

namespace PersonDirectory.Application.DTOs;

public class AddRelationDto
{
    public int RelatedPersonId { get; set; }
    public RelationType RelationType { get; set; }
}