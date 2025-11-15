using PersonDirectory.Domain.Enums;

namespace PersonDirectory.Application.DTOs;

public class PersonSearchFilterDto
{
    public string? Search { get; set; }

    public string? FirstName { get; set; }
    public string? LastName { get; set; }
    public string? PersonalNumber { get; set; }
    public Gender? Gender { get; set; }
    public int? CityId { get; set; }

    public int Page { get; set; } = 1;
    public int PageSize { get; set; } = 20;
}