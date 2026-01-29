namespace Domain.Aggregates.Product;

public static class ProductRules
{
    public const string IsNameValidErrorMessage =
        "Product name must be non-empty and up to 100 characters long.";

    public const string IsDescriptionValidErrorMessage =
        "Product description must be up to 500 characters long.";

    public static bool IsNameValid(string name)
    {
        return !string.IsNullOrWhiteSpace(name) && name.Length <= 100;
    }

    public static bool IsDescriptionValid(string description)
    {
        return description.Length <= 500;
    }
}
