using PersonDirectory.Domain.Entities;
using PersonDirectory.Domain.Enums;
using Microsoft.EntityFrameworkCore;

namespace PersonDirectory.Infrastructure.Persistence;

public static class DbSeed
{
    public static async Task SeedAsync(PersonDirectoryDbContext db)
    {
        if (await db.Persons.AnyAsync())
            return;

        var tbilisi = new City("Tbilisi");
        var batumi = new City("Batumi");
        var kutaisi = new City("Kutaisi");

        db.Cities.AddRange(tbilisi, batumi, kutaisi);

        var p1 = new Person(
            firstName: "Giorgi",
            lastName: "Beridze",
            gender: Gender.Male,
            personalNumber: Domain.ValueObjects.PersonalNumber.Create("01001001001"),
            birthDate: new DateTime(1990, 1, 10),
            cityId: 1
        );

        p1.SetPicture(null);
        p1.AddPhone(PhoneType.Mobile, "599111111");
        p1.AddPhone(PhoneType.Office, "322123456");

        var p2 = new Person(
            firstName: "Ana",
            lastName: "Kavtaradze",
            gender: Gender.Female,
            personalNumber: Domain.ValueObjects.PersonalNumber.Create("01001001002"),
            birthDate: new DateTime(1995, 5, 15),
            cityId: 1
        );

        p2.AddPhone(PhoneType.Mobile, "595222222");

        var p3 = new Person(
            firstName: "Lasha",
            lastName: "Gelashvili",
            gender: Gender.Male,
            personalNumber: Domain.ValueObjects.PersonalNumber.Create("01001001003"),
            birthDate: new DateTime(1988, 3, 20),
            cityId: 2
        );

        p3.AddPhone(PhoneType.Mobile, "577333333");
        p3.AddPhone(PhoneType.Home, "042123456");

        db.Persons.AddRange(p1, p2, p3);

        await db.SaveChangesAsync();

        p1.AddRelation(p2.Id, RelationType.Relative);
        p1.AddRelation(p3.Id, RelationType.Colleague);

        p2.AddRelation(p1.Id, RelationType.Relative);

        await db.SaveChangesAsync();
    }
}
