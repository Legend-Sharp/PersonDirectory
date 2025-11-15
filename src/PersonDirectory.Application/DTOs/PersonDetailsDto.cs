namespace PersonDirectory.Application.DTOs;

public class PersonDetailsDto
{
    public int Id { get; set; }

    public string FirstName { get; set; } = null!;
    public string LastName { get; set; } = null!;
    public string Gender { get; set; } = null!;
    public string PersonalNumber { get; set; } = null!;
    public DateTime BirthDate { get; set; }

    public int CityId { get; set; }
    public string CityName { get; set; } = null!;

    public string? PicturePath { get; set; }

    public List<PhoneDto> Phones { get; set; } = [];
    public List<RelationDto> Relations { get; set; } = [];
}