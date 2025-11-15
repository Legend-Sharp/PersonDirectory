using PersonDirectory.Domain.Enums;
using PersonDirectory.Domain.Exceptions;

namespace PersonDirectory.Domain.Entities;

public class PersonPhone
{
    public int Id { get; private set; }
    public int PersonId { get; private set; }
    public Person Person { get; private set; } = null!;
    public PhoneType Type { get; private set; }
    public string Number { get; private set; } = null!;


    public PersonPhone(PhoneType type, string number)
    {
        SetType(type);
        SetNumber(number);
    }

    private void SetType(PhoneType type)
    {
        Type = type;
    }

    private void SetNumber(string number)
    {
        if (string.IsNullOrWhiteSpace(number))
            throw new DomainException("person.phone.number.required");

        var trimmed = number.Trim();
        if (trimmed.Length < 4 || trimmed.Length > 50)
            throw new DomainException("person.phone.number.length");

        Number = trimmed;
    }
}