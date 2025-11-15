using PersonDirectory.Domain.Enums;
using PersonDirectory.Domain.Exceptions;
using PersonDirectory.Domain.Helpers;
using PersonDirectory.Domain.ValueObjects;

namespace PersonDirectory.Domain.Entities;

public class Person
{
    private readonly List<PersonPhone> _phones = [];
    private readonly List<PersonRelation> _relations = [];

    public Person(
        string firstName,
        string lastName,
        Gender gender,
        PersonalNumber personalNumber,
        DateTime birthDate,
        int cityId)
    {
        SetFirstName(firstName);
        SetLastName(lastName);
        SetGender(gender);
        SetPersonalNumber(personalNumber);
        SetBirthDate(birthDate);
        SetCity(cityId);
    }

    public int Id { get; private set; }
    public string FirstName { get; private set; } = null!;
    public string LastName  { get; private set; } = null!;
    public Gender Gender { get; private set; }
    public PersonalNumber PersonalNumber { get; private set; } = null!;
    public DateTime BirthDate { get; private set; }
    public int CityId { get; private set; }
    public City City { get; private set; } = null!;
    public string? PicturePath { get; private set; }

    public IReadOnlyCollection<PersonPhone> Phones => _phones.AsReadOnly();
    public IReadOnlyCollection<PersonRelation> Relations => _relations.AsReadOnly();

    #region Setters with invariants

    public void SetFirstName(string value)
    {
        FirstName = NameValidator.ValidatePersonName(value, "person.firstname");
    }

    public void SetLastName(string value)
    {
        LastName = NameValidator.ValidatePersonName(value, "person.lastname");
    }

    public void SetGender(Gender gender)
    {
        Gender = gender;
    }

    public void SetPersonalNumber(PersonalNumber personalNumber)
    {
        PersonalNumber = personalNumber ?? throw new ArgumentNullException(nameof(personalNumber));
    }

    public void SetBirthDate(DateTime birthDate)
    {
        if (CalculateAge(birthDate, DateTime.UtcNow) < 18)
            throw new DomainException("person.birthdate.under18");

        BirthDate = birthDate.Date;
    }

    public void SetCity(int cityId)
    {
        if (cityId <= 0)
            throw new DomainException("person.city.required");

        CityId = cityId;
    }

    public void SetPicture(string? relativePath)
    {
        PicturePath = relativePath;
    }

    #endregion

    #region Phones

    public void ClearPhones()
    {
        _phones.Clear();
    }

    public void AddPhone(PhoneType type, string number)
    {
        var phone = new PersonPhone(type, number);
        _phones.Add(phone);
    }

    public void ReplacePhones(IEnumerable<(PhoneType type, string number)> phones)
    {
        _phones.Clear();
        foreach (var (type, number) in phones)
        {
            AddPhone(type, number);
        }
    }

    #endregion

    #region Relations

    public void AddRelation(int relatedPersonId, RelationType type)
    {
        if (relatedPersonId <= 0)
            throw new DomainException("person.relation.related.required");

        if (relatedPersonId == Id && Id != 0)
            throw new DomainException("person.relation.self");

        if (_relations.Any(r => r.RelatedPersonId == relatedPersonId && r.RelationType == type))
            throw new DomainException("person.relation.duplicates");

        var relation = new PersonRelation(Id, relatedPersonId, type);
        _relations.Add(relation);
    }

    public void RemoveRelation(int relatedPersonId, RelationType type)
    {
        var relation = _relations
            .FirstOrDefault(r => r.RelatedPersonId == relatedPersonId && r.RelationType == type);

        if (relation is not null)
            _relations.Remove(relation);
    }

    #endregion

    private static int CalculateAge(DateTime birthDate, DateTime now)
    {
        var age = now.Year - birthDate.Year;
        if (birthDate.Date > now.Date.AddYears(-age))
            age--;
        return age;
    }
}
