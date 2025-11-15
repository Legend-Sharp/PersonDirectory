using PersonDirectory.Domain.Exceptions;

namespace PersonDirectory.Domain.Helpers;

public static class NameValidator
{
    public static string ValidatePersonName(string value, string fieldCode)
    {
        if (string.IsNullOrWhiteSpace(value))
            throw new DomainException($"{fieldCode}.required");

        var trimmed = value.Trim();

        if (trimmed.Length is < 2 or > 50)
            throw new DomainException($"{fieldCode}.length");

        var hasGeo = false;
        var hasLat = false;

        foreach (var ch in trimmed)
        {
            if (IsGeorgianLetter(ch)) hasGeo = true;
            else if (IsLatinLetter(ch)) hasLat = true;
            else
                throw new DomainException($"{fieldCode}.invalidchars");
        }

        if (hasGeo && hasLat)
            throw new DomainException($"{fieldCode}.mixedalphabets");

        return trimmed;
    }

    private static bool IsGeorgianLetter(char ch)
    {
        return ch is >= '\u10A0' and <= '\u10FF';
    }

    private static bool IsLatinLetter(char ch)
    {
        return ch is >= 'A' and <= 'Z' or >= 'a' and <= 'z';
    }
}