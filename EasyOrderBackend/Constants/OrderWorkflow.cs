namespace EasyOrderBackend.Constants;

public static class OrderWorkflow
{
    private static readonly IReadOnlyDictionary<string, IReadOnlySet<string>> AdminTransitions =
        new Dictionary<string, IReadOnlySet<string>>(StringComparer.Ordinal)
        {
            [OrderStatus.Submitted] = new HashSet<string>([OrderStatus.Preparing, OrderStatus.Cancelled]),
            [OrderStatus.Preparing] = new HashSet<string>([OrderStatus.Served, OrderStatus.Cancelled]),
            [OrderStatus.Paid] = new HashSet<string>([OrderStatus.Completed])
        };

    public static bool CanAdminTransition(string current, string next) =>
        AdminTransitions.TryGetValue(current, out var allowed) && allowed.Contains(next);

    public static bool CanSettle(string status) => status == OrderStatus.Served;

    public static bool IsKnownStatus(string status) => status is
        OrderStatus.Submitted or OrderStatus.Preparing or OrderStatus.Served or
        OrderStatus.Paid or OrderStatus.Completed or OrderStatus.Cancelled;
}
