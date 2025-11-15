using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using PersonDirectory.Domain.Entities;
using PersonDirectory.Domain.ValueObjects;

namespace PersonDirectory.Infrastructure.Persistence.Configurations;

public class PersonConfiguration : IEntityTypeConfiguration<Person>
{
    public void Configure(EntityTypeBuilder<Person> builder)
    {
        builder.ToTable("Persons");

        builder.HasKey(p => p.Id);

        builder.Property(p => p.FirstName)
            .HasMaxLength(50)
            .IsRequired();

        builder.Property(p => p.LastName)
            .HasMaxLength(50)
            .IsRequired();

        builder.Property(p => p.Gender)
            .IsRequired();

        builder.Property(p => p.PersonalNumber)
            .HasConversion(
                v => v.Value,
                v => PersonalNumber.Create(v))
            .HasMaxLength(11)
            .IsUnicode(false)
            .IsRequired();

        builder.HasIndex(p => p.PersonalNumber)
            .IsUnique();

        builder.Property(p => p.BirthDate)
            .HasColumnType("date")
            .IsRequired();

        builder.Property(p => p.PicturePath)
            .HasMaxLength(200);

        builder.Property(p => p.CityId)
            .IsRequired();

        builder.HasOne(p => p.City)
            .WithMany()
            .HasForeignKey(p => p.CityId)
            .OnDelete(DeleteBehavior.Restrict);

        builder.HasMany(p => p.Phones)
            .WithOne(ph => ph.Person)
            .HasForeignKey(ph => ph.PersonId)
            .OnDelete(DeleteBehavior.Cascade);

        builder.HasMany(p => p.Relations)
            .WithOne(r => r.Person)
            .HasForeignKey(r => r.PersonId)
            .OnDelete(DeleteBehavior.Cascade);
    }
}