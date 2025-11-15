using PersonDirectory.Application.DTOs;
using PersonDirectory.Domain.Entities;

namespace PersonDirectory.Application.Interfaces;

public interface IPersonRepository
{
    Task<Person?> GetByIdAsync(int id, bool includeDetails = false, CancellationToken ct = default);
    Task AddAsync(Person person, CancellationToken ct = default);
    void Remove(Person person);
    
    Task<bool> ExistsByPersonalNumberAsync(string personalNumber, int? excludeId = null, CancellationToken ct = default);

    IQueryable<Person> Query();
}