namespace PersonDirectory.Application.DTOs;

public class PersonListItemDto
{
    public int Id { get; set; }

    public string? FirstName { get; set; }
    public string? LastName { get; set; }
    public string? PersonalNumber { get; set; }
    public string? CityName { get; set; }
}