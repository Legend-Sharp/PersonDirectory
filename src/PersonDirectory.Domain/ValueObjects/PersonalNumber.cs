using PersonDirectory.Domain.Exceptions;

namespace PersonDirectory.Domain.ValueObjects;

public sealed class PersonalNumber : IEquatable<PersonalNumber>
{
    public string Value { get; }

    private PersonalNumber(string value)
    {
        Value = value;
    }

    public static PersonalNumber Create(string value)
    {
        if (string.IsNullOrWhiteSpace(value))
            throw new DomainException("person.personalnumber.required");

        var trimmed = value.Trim();

        if (trimmed.Length != 11 || !trimmed.All(char.IsDigit))
            throw new DomainException("person.personalnumber.invalid");

        return new PersonalNumber(trimmed);
    }

    public bool Equals(PersonalNumber? other)
        => other is not null && Value == other.Value;

    public override bool Equals(object? obj)
        => Equals(obj as PersonalNumber);

    public override int GetHashCode()
        => Value.GetHashCode();

    public override string ToString() => Value;

    public static implicit operator string(PersonalNumber personalNumber) 
        => personalNumber.Value;
}