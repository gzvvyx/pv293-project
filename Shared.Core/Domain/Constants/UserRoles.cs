namespace Shared.Core.Domain.Constants;

public static class UserRoles
{
    public const string Admin = "Admin";
    public const string Customer = "Customer";

    public static readonly string[] AllRoles = [Admin, Customer];
}
