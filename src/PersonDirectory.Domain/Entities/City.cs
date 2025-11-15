namespace PersonDirectory.Domain.Entities;

public class City(string name)
{
    public int Id { get; private set; }
    public string Name { get; private set; } = name ?? throw new ArgumentNullException(nameof(name));
}