using Microsoft.EntityFrameworkCore;
using PersonDirectory.Application.Interfaces;
using PersonDirectory.Domain.Entities;
using PersonDirectory.Infrastructure.Persistence;

namespace PersonDirectory.Infrastructure.Repositories;

public class PersonRepository(PersonDirectoryDbContext db) : IPersonRepository
{
    public async Task<Person?> GetByIdAsync(int id, bool includeDetails = false, CancellationToken ct = default)
    {
        IQueryable<Person> query = db.Persons;

        if (includeDetails)
        {
            query = query
                .Include(p => p.Phones)
                .Include(p => p.Relations)
                .ThenInclude(r => r.RelatedPerson)
                .Include(p => p.City);
        }

        return await query.FirstOrDefaultAsync(p => p.Id == id, ct);
    }
    
    public async Task<bool> ExistsByPersonalNumberAsync(string personalNumber, int? excludeId = null, CancellationToken ct = default)
    {
        var query = db.Persons.AsQueryable();

        if (excludeId.HasValue)
            query = query.Where(p => p.Id != excludeId.Value);

        var list = await query.ToListAsync(ct);

        return list.Any(p => p.PersonalNumber.Value == personalNumber);
    }

    public async Task AddAsync(Person person, CancellationToken ct = default)
    {
        await db.Persons.AddAsync(person, ct);
    }

    public void Remove(Person person)
    {
        db.Persons.Remove(person);
    }

    public IQueryable<Person> Query()
        => db.Persons
            .Include(p => p.Relations)
            .Include(p => p.City)
            .Include(p => p.Phones);
}