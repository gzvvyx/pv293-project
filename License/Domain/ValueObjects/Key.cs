using Shared.Core.Domain;

namespace License.Domain.ValueObjects;

public class Key : Entity
{
    private Key()
    {
    }

    public string Value { get; private set; } = string.Empty;

    public static Key Create()
    {
        return new Key
        {
            Value = Guid.NewGuid().ToString("N").ToUpper()
        };
    }

    public static Key Create(string value)
    {
        return new Key
        {
            Value = value
        };
    }
}
