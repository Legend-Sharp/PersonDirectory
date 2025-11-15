using PersonDirectory.Application.Common;
using PersonDirectory.Application.DTOs;
using PersonDirectory.Application.Interfaces;
using PersonDirectory.Domain.Entities;
using PersonDirectory.Domain.Exceptions;
using PersonDirectory.Domain.ValueObjects;

namespace PersonDirectory.Application.Services;

public class PersonService(IPersonRepository personRepository, IUnitOfWork unitOfWork) : IPersonService
{
    public async Task<int> CreateAsync(PersonCreateDto dto, CancellationToken ct = default)
    {
        var pn = PersonalNumber.Create(dto.PersonalNumber);

        var exists = await personRepository
            .ExistsByPersonalNumberAsync(pn.Value, ct: ct);

        if (exists)
            throw DomainException.Conflict("person.personalnumber.duplicate");

        var person = new Person(
            dto.FirstName,
            dto.LastName,
            dto.Gender,
            pn,
            dto.BirthDate,
            dto.CityId);

        if (dto.Phones is { Count: > 0 })
        {
            foreach (var phone in dto.Phones)
            {
                person.AddPhone(phone.Type, phone.Number);
            }
        }

        await personRepository.AddAsync(person, ct);
        await unitOfWork.SaveChangesAsync(ct);

        return person.Id;
    }

    public async Task UpdateAsync(int id, PersonUpdateDto dto, CancellationToken ct = default)
    {
        var person = await personRepository.GetByIdAsync(id, includeDetails: true, ct);
        if (person is null)
            throw DomainException.NotFound("person.notfound");

        var pn = PersonalNumber.Create(dto.PersonalNumber);

        var duplicate = await personRepository
            .ExistsByPersonalNumberAsync(pn.Value, excludeId: id, ct: ct);

        if (duplicate)
            throw DomainException.Conflict("person.personalnumber.duplicate");

        person.SetFirstName(dto.FirstName);
        person.SetLastName(dto.LastName);
        person.SetGender(dto.Gender);
        person.SetPersonalNumber(pn);
        person.SetBirthDate(dto.BirthDate);
        person.SetCity(dto.CityId);

        person.ReplacePhones(dto.Phones.Select(x => (x.Type, x.Number)));

        await unitOfWork.SaveChangesAsync(ct);
    }

    public async Task UpdatePictureAsync(int id, string relativePath, CancellationToken ct = default)
    {
        var person = await personRepository.GetByIdAsync(id, includeDetails: false, ct);
        if (person is null)
            throw DomainException.NotFound("person.notfound");

        person.SetPicture(relativePath);

        await unitOfWork.SaveChangesAsync(ct);
    }

    public async Task AddRelationAsync(int id, AddRelationDto dto, CancellationToken ct = default)
    {
        var person = await personRepository.GetByIdAsync(id, includeDetails: true, ct);
        if (person is null)
            throw DomainException.NotFound("person.notfound");

        var related = await personRepository.GetByIdAsync(dto.RelatedPersonId, ct: ct);
        if (related is null)
            throw DomainException.NotFound("person.relation.related.notfound");

        person.AddRelation(dto.RelatedPersonId, dto.RelationType);

        await unitOfWork.SaveChangesAsync(ct);
    }

    public async Task RemoveRelationAsync(int id, AddRelationDto dto, CancellationToken ct = default)
    {
        var person = await personRepository.GetByIdAsync(id, includeDetails: true, ct);
        if (person is null)
            throw DomainException.NotFound("person.notfound");
        
        var related = await personRepository.GetByIdAsync(dto.RelatedPersonId, ct: ct);
        if (related is null)
            throw DomainException.NotFound("person.relation.related.notfound");

        person.RemoveRelation(dto.RelatedPersonId, dto.RelationType);

        await unitOfWork.SaveChangesAsync(ct);
    }

    public async Task DeleteAsync(int id, CancellationToken ct = default)
    {
        var person = await personRepository.GetByIdAsync(id, includeDetails: false, ct);
        if (person is null)
            return;

        personRepository.Remove(person);
        await unitOfWork.SaveChangesAsync(ct);
    }

    public async Task<PersonDetailsDto?> GetByIdAsync(int id, CancellationToken ct = default)
    {
        var person = await personRepository.GetByIdAsync(id, includeDetails: true, ct);
        if (person is null)
            return null;

        return new PersonDetailsDto
        {
            Id = person.Id,
            FirstName = person.FirstName,
            LastName = person.LastName,
            Gender = person.Gender.ToString(),
            PersonalNumber = person.PersonalNumber.Value,
            BirthDate = person.BirthDate,
            CityId = person.CityId,
            CityName = person.City.Name,
            PicturePath = person.PicturePath,
            Phones = person.Phones
                .Select(ph => new PhoneDto
                {
                    Type = ph.Type,
                    Number = ph.Number
                })
                .ToList(),
            Relations = person.Relations
                .Select(r => new RelationDto
                {
                    RelatedPersonId = r.RelatedPersonId,
                    RelationType = r.RelationType,
                    RelatedPersonFullName = r.RelatedPerson != null
                        ? $"{r.RelatedPerson.FirstName} {r.RelatedPerson.LastName}"
                        : null
                })
                .ToList()
        };
    }

    public PagedResult<PersonListItemDto> Search(PersonSearchFilterDto filter)
    {
        var persons = personRepository.Query().ToList();

        if (!string.IsNullOrWhiteSpace(filter.Search))
        {
            var s = filter.Search.Trim();
            persons = persons
                .Where(p =>
                    p.FirstName.Contains(s, StringComparison.OrdinalIgnoreCase) ||
                    p.LastName.Contains(s, StringComparison.OrdinalIgnoreCase) ||
                    p.PersonalNumber.Value.Contains(s))
                .ToList();
        }

        if (!string.IsNullOrWhiteSpace(filter.FirstName))
        {
            var fn = filter.FirstName.Trim();
            persons = persons
                .Where(p => p.FirstName.Contains(fn, StringComparison.OrdinalIgnoreCase))
                .ToList();
        }

        if (!string.IsNullOrWhiteSpace(filter.LastName))
        {
            var ln = filter.LastName.Trim();
            persons = persons
                .Where(p => p.LastName.Contains(ln, StringComparison.OrdinalIgnoreCase))
                .ToList();
        }

        if (!string.IsNullOrWhiteSpace(filter.PersonalNumber))
        {
            var pn = filter.PersonalNumber.Trim();
            persons = persons
                .Where(p => p.PersonalNumber.Value.Contains(pn))
                .ToList();
        }

        if (filter.Gender.HasValue)
        {
            persons = persons
                .Where(p => p.Gender == filter.Gender.Value)
                .ToList();
        }

        if (filter.CityId.HasValue)
        {
            persons = persons
                .Where(p => p.CityId == filter.CityId.Value)
                .ToList();
        }

        var page = filter.Page <= 0 ? 1 : filter.Page;
        var pageSize = filter.PageSize <= 0 ? 20 : filter.PageSize;

        var total = persons.Count;

        var items = persons
            .OrderBy(p => p.Id)
            .Skip((page - 1) * pageSize)
            .Take(pageSize)
            .Select(p => new PersonListItemDto
            {
                Id = p.Id,
                FirstName = p.FirstName,
                LastName = p.LastName,
                PersonalNumber = p.PersonalNumber.Value,
                CityName = p.City.Name
            })
            .ToList();

        return new PagedResult<PersonListItemDto>(items, total, page, pageSize);
    }

    public List<PersonRelationsReportItemDto> GetRelationsReport()
    {
        var persons = personRepository.Query().ToList();

        var result = persons
            .Select(p => new PersonRelationsReportItemDto
            {
                PersonId = p.Id,
                FullName = $"{p.FirstName} {p.LastName}",
                Relations = p.Relations
                    .GroupBy(r => r.RelationType)
                    .Select(g => new RelationCountDto
                    {
                        RelationType = g.Key.ToString(),
                        Count = g.Count()
                    })
                    .ToList()
            })
            .ToList();

        return result;
    }
}