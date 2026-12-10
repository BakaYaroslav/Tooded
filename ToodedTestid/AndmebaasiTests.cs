using Microsoft.Data.Sqlite;
using Microsoft.EntityFrameworkCore;
using Tooded_2;
using Xunit;

namespace ToodedTestid;

public class AndmebaasiTests : IDisposable
{
    private readonly SqliteConnection yhendus;
    private readonly AppDbContext db;

    public AndmebaasiTests()
    {
        // Avame ajutise andmebaasi mälus
        yhendus = new SqliteConnection("Data Source=:memory:");
        yhendus.Open();

        var options = new DbContextOptionsBuilder<AppDbContext>()
            .UseSqlite(yhendus)
            .Options;

        db = new AppDbContext(options);

        // Loome tabelid mudeli järgi, ilma SQL Serveri migratsioonideta
        db.Database.EnsureCreated();
    }

    [Fact]
    public void SaveChanges_UusToode_SalvestabToote()
    {
        // Arrange — loome kategooria ja toote
        var kategooria = new Kategooria
        {
            nimetus = "phones"
        };

        var toode = new Toode
        {
            Toodenimetus = "Telefon",
            Hind = 100m,
            Kogus = 5,
            Kategooria = kategooria
        };

        // Act — salvestame toote koos kategooriaga
        db.Toodetabel.Add(toode);
        db.SaveChanges();

        // Eemaldame jälgitavad objektid, et lugeda andmed andmebaasist
        db.ChangeTracker.Clear();

        // Assert — andmebaasis peab olema üks õige nimega toode
        var salvestatud = Assert.Single(db.Toodetabel.ToList());
        Assert.Equal("Telefon", salvestatud.Toodenimetus);
    }

    [Fact]
    public void SaveChanges_OlematuKategooria_ViskabErindi()
    {
        // Arrange — kategooriat numbriga 999 ei ole olemas
        var toode = new Toode
        {
            Toodenimetus = "Telefon",
            Hind = 100m,
            Kogus = 5,
            KategooriaId = 999
        };

        db.Toodetabel.Add(toode);

        // Act ja Assert — olematu kategooriaga toodet ei saa salvestada
        Assert.Throws<DbUpdateException>(() => db.SaveChanges());
    }

    [Fact]
    public void Include_Kategooria_LaebSeotudTooted()
    {
        // Arrange — salvestame kategooria koos tootega
        var kategooria = new Kategooria
        {
            nimetus = "phones"
        };

        db.Toodetabel.Add(new Toode
        {
            Toodenimetus = "Telefon",
            Hind = 100m,
            Kogus = 5,
            Kategooria = kategooria
        });

        db.SaveChanges();
        db.ChangeTracker.Clear();

        // Act — loeme kategooria koos selle toodetega
        var tulemus = db.Kategooriatabel
            .Include(k => k.Tooded)
            .Single();

        // Assert — kategoorial on üks õige nimega toode
        var salvestatudToode = Assert.Single(tulemus.Tooded);
        Assert.Equal("Telefon", salvestatudToode.Toodenimetus);
    }
    public void Dispose()
    {
        // Sulgeme ühenduse ja vabastame ajutise andmebaasi
        db.Dispose();
        yhendus.Dispose();
    }
}
