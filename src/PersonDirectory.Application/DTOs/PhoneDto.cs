using PersonDirectory.Domain.Enums;

namespace PersonDirectory.Application.DTOs;

public class PhoneDto
{
    public PhoneType Type { get; set; }
    public string Number { get; set; } = null!;
}