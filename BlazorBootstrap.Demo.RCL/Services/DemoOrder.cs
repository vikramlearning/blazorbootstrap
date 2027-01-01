namespace BlazorBootstrap.Demo.RCL.Services;

/// <summary>
/// The sample orders the Advanced Filter demos show. The data is fixed, so every example always gives the same rows.
/// </summary>
public class DemoOrder
{
    public int Id { get; set; }

    public DemoOrderCustomer? Customer { get; set; }

    public DemoOrderStatus Status { get; set; }

    public decimal Amount { get; set; }

    public DateTime OrderedOn { get; set; }

    public DateOnly? ShippedOn { get; set; }

    public bool IsPriority { get; set; }

    public int Rating { get; set; }

    public static List<DemoOrder> GetAll() =>
    [
        Create(1001, "Northwind Traders", "Seattle", DemoOrderStatus.Delivered, 1240m, new(2026, 9, 3, 9, 15, 0), new(2026, 9, 6), false, 3),
        Create(1002, "Contoso", "London", DemoOrderStatus.Shipped, 310.50m, new(2026, 10, 12, 14, 30, 0), new(2026, 10, 15), true, 2),
        Create(1003, "Fabrikam", "Hyderabad", DemoOrderStatus.Pending, 89m, new(2026, 11, 2, 11, 5, 0), null, false, 1),
        Create(1004, "Adventure Works", "Toronto", DemoOrderStatus.Paid, 2750m, new(2026, 11, 5, 16, 45, 0), null, true, 3),
        Create(1005, "Tailspin Toys", "Seattle", DemoOrderStatus.Cancelled, 45.99m, new(2026, 9, 21, 8, 0, 0), null, false, 2),
        Create(1006, "Wingtip Toys", "Berlin", DemoOrderStatus.Delivered, 670m, new(2026, 10, 1, 10, 20, 0), new(2026, 10, 4), false, 3),
        Create(1007, "Contoso", "Manchester", DemoOrderStatus.Paid, 1520m, new(2026, 11, 18, 13, 10, 0), null, false, 2),
        Create(1008, "Litware", "Hyderabad", DemoOrderStatus.Shipped, 980m, new(2026, 11, 20, 9, 40, 0), new(2026, 11, 24), true, 1),
        Create(1009, "Northwind Traders", "Portland", DemoOrderStatus.Pending, 1999m, new(2026, 12, 1, 15, 25, 0), null, true, 3),
        Create(1010, "Fabrikam", "Bengaluru", DemoOrderStatus.Delivered, 150m, new(2026, 9, 14, 12, 0, 0), new(2026, 9, 19), false, 2),
        Create(1011, "Proseware", "London", DemoOrderStatus.Shipped, 3400m, new(2026, 12, 3, 17, 50, 0), new(2026, 12, 7), true, 3),
        Create(1012, "Adventure Works", "Montreal", DemoOrderStatus.Delivered, 415m, new(2026, 10, 19, 10, 35, 0), new(2026, 10, 23), false, 1)
    ];

    /// <summary>
    /// Returns a longer list of orders, made from the same customers. It is the same on every call.
    /// </summary>
    public static List<DemoOrder> GetMany(int count)
    {
        var samples = GetAll();

        return Enumerable.Range(0, count)
            .Select(index =>
            {
                var sample = samples[index % samples.Count];
                var status = (DemoOrderStatus)(index * 7 % 5);
                var orderedOn = new DateTime(2026, 7, 1, 8, 0, 0).AddHours(index * 17.5);

                return Create(5001 + index,
                    sample.Customer!.Name!,
                    sample.Customer.City!,
                    status,
                    40m + index * 379 % 2900,
                    orderedOn,
                    status is DemoOrderStatus.Shipped or DemoOrderStatus.Delivered ? DateOnly.FromDateTime(orderedOn.AddDays(3)) : null,
                    index % 6 == 0,
                    index % 3 + 1);
            })
            .ToList();
    }

    private static DemoOrder Create(int id, string customer, string city, DemoOrderStatus status, decimal amount, DateTime orderedOn, DateOnly? shippedOn, bool isPriority, int rating) =>
        new()
        {
            Id = id,
            Customer = new DemoOrderCustomer { Id = id, Name = customer, City = city },
            Status = status,
            Amount = amount,
            OrderedOn = orderedOn,
            ShippedOn = shippedOn,
            IsPriority = isPriority,
            Rating = rating
        };
}

public class DemoOrderCustomer
{
    public int Id { get; set; }

    public string? Name { get; set; }

    public string? City { get; set; }
}

public enum DemoOrderStatus
{
    Pending,
    Paid,
    Shipped,
    Delivered,
    Cancelled
}
