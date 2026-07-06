namespace Identity.Constants;


public static class Roles
{
    public const string Admin = "Admin";
    public const string Customer = "Customer";
    public const string InventoryManager = "InventoryManager";

    public static readonly IReadOnlyList<string> All =
    [
        Admin,
        Customer,
        InventoryManager
    ];
}
