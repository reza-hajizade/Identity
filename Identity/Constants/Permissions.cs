namespace Identity.Constants;

public static class Permissions
{
    public const string OrdersCreate = "orders.create";
    public const string OrdersRead = "orders.read";
    public const string OrdersCancel = "orders.cancel";

    public const string InventoryRead = "inventory.read";
    public const string InventoryUpdate = "inventory.update";
    public const string InventoryReserve = "inventory.reserve";

    public static readonly IReadOnlyList<string> All =
    [
        OrdersCreate,
        OrdersRead,
        OrdersCancel,
        InventoryRead,
        InventoryUpdate,
        InventoryReserve
    ];
}
