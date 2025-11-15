using PersonDirectory.Domain.Enums;

namespace PersonDirectory.Application.DTOs;

public class PersonCreateDto
{
    public string FirstName { get; set; } = null!;
    public string LastName { get; set; } = null!;
    public Gender Gender { get; set; }
    public string PersonalNumber { get; set; } = null!;
    public DateTime BirthDate { get; set; }
    public int CityId { get; set; }

    public List<PhoneDto> Phones { get; set; } = [];
}