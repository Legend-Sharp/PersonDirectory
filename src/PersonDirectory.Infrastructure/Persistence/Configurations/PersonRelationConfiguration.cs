using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using PersonDirectory.Domain.Entities;

namespace PersonDirectory.Infrastructure.Persistence.Configurations;

public class PersonRelationConfiguration : IEntityTypeConfiguration<PersonRelation>
{
    public void Configure(EntityTypeBuilder<PersonRelation> builder)
    {
        builder.ToTable("PersonRelations");

        builder.HasKey(r => r.Id);

        builder.Property(r => r.PersonId).IsRequired();
        builder.Property(r => r.RelatedPersonId).IsRequired();
        builder.Property(r => r.RelationType).IsRequired();

        builder.HasOne(r => r.Person)
            .WithMany(p => p.Relations)
            .HasForeignKey(r => r.PersonId)
            .OnDelete(DeleteBehavior.Cascade);

        builder.HasOne(r => r.RelatedPerson)
            .WithMany()
            .HasForeignKey(r => r.RelatedPersonId)
            .OnDelete(DeleteBehavior.NoAction);

        builder.HasIndex(r => new { r.PersonId, r.RelatedPersonId, r.RelationType })
            .IsUnique();
    }
}