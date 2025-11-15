using PersonDirectory.Domain.Enums;
using PersonDirectory.Domain.Exceptions;

namespace PersonDirectory.Domain.Entities;

public class PersonRelation
{
    public int Id { get; private set; }
    public int PersonId { get; private set; }
    public Person Person { get; private set; } = null!;
    public int RelatedPersonId { get; private set; }
    public Person? RelatedPerson { get; private set; }
    public RelationType RelationType { get; private set; }

    public PersonRelation(int personId, int relatedPersonId, RelationType relationType)
    {
        if (personId == relatedPersonId)
            throw new DomainException("person.relation.self");

        PersonId = personId;
        RelatedPersonId = relatedPersonId;
        RelationType = relationType;
    }
}