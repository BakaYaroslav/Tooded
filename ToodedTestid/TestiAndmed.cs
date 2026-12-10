using Microsoft.Data.Sqlite;
using Microsoft.EntityFrameworkCore;
using Tooded_2;

namespace ToodedTestid;

internal static class TestiAndmed
{
    public static readonly DateTimeOffset Now = new(2026, 12, 10, 12, 0, 0, TimeSpan.Zero);

    public static ShopProduct Telefon(int id = 1, decimal hind = 100m, int kogus = 5) => new()
    {
        Id = id, Name = "Samsung Galaxy S24", Price = hind, Stock = kogus,
        Image = "Products/test.png",
        Details = new ProductDetails
        {
            SourceKey = "test:" + id, Name = new("Samsung Galaxy S24"),
            Category = "phones", Kind = "phone", Brand = "Samsung",
            Specs = new() { ["ram"] = "8 GB", ["storage"] = "128 GB" }
        }
    };

    public static Promotion Kampaania() => new()
    {
        Id = "testkampaania", Title = new("Testkampaania"), Percent = 20m,
        Starts = Now.AddDays(-1), Ends = Now.AddDays(1)
    };
}

public abstract class SqliteTest : IDisposable
{
    private readonly SqliteConnection connection;
    protected AppDbContext Db { get; }
    protected SqliteTest()
    {
        // Iga testi jaoks avatakse eraldi mälus olev andmebaas.
        connection = new SqliteConnection("Data Source=:memory:");
        connection.Open();
        Db = NewContext();
        Db.Database.EnsureCreated();
    }

    protected AppDbContext NewContext() => new(
        new DbContextOptionsBuilder<AppDbContext>().UseSqlite(connection).Options);

    public void Dispose()
    {
        Db.Dispose();
        connection.Dispose();
    }
}
