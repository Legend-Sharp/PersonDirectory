using Microsoft.EntityFrameworkCore;
using PersonDirectory.Application.Interfaces;
using PersonDirectory.Domain.Entities;

namespace PersonDirectory.Infrastructure.Persistence;

public class PersonDirectoryDbContext(DbContextOptions<PersonDirectoryDbContext> options) : DbContext(options), IUnitOfWork
{
    public DbSet<Person> Persons => Set<Person>();
    public DbSet<PersonPhone> PersonPhones => Set<PersonPhone>();
    public DbSet<PersonRelation> PersonRelations => Set<PersonRelation>();
    public DbSet<City> Cities => Set<City>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        modelBuilder.ApplyConfigurationsFromAssembly(typeof(PersonDirectoryDbContext).Assembly);
    }

    public Task<int> SaveChangesAsync(CancellationToken cancellationToken = default)
        => base.SaveChangesAsync(cancellationToken);
}