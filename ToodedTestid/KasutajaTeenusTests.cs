using Microsoft.Data.Sqlite;
using Microsoft.EntityFrameworkCore;
using Tooded_2;
using Xunit;

namespace ToodedTestid;

public class KasutajaTeenusTests : IDisposable
{
    private readonly SqliteConnection yhendus;
    private readonly AppDbContext db;
    private readonly KasutajaTeenus teenus;

    public KasutajaTeenusTests()
    {
        // Loome iga testi jaoks eraldi andmebaasi
        yhendus = new SqliteConnection("Data Source=:memory:");
        yhendus.Open();

        var options = new DbContextOptionsBuilder<AppDbContext>()
            .UseSqlite(yhendus)
            .Options;

        db = new AppDbContext(options);
        db.Database.EnsureCreated();

        // Lisame teadaoleva kasutajanime ja parooliga testkasutaja
        db.Kasutajatabel.Add(new Kasutaja
        {
            Kasutajanimi = "testkasutaja",
            ParoolHash = Parool.Hashi("salajane"),
            Roll = "Admin"
        });

        db.SaveChanges();
        db.ChangeTracker.Clear();

        teenus = new KasutajaTeenus(db);
    }

    [Fact]
    public void LogiSisse_OigedAndmed_TagastabKasutaja()
    {
        // Act — sisestame õige kasutajanime ja parooli
        var kasutaja = teenus.LogiSisse("testkasutaja", "salajane");

        // Assert — saame õige kasutaja
        Assert.NotNull(kasutaja);
        Assert.Equal("testkasutaja", kasutaja.Kasutajanimi);
        Assert.Equal("Admin", kasutaja.Roll);
    }

    [Fact]
    public void LogiSisse_ValeParool_TagastabNull()
    {
        // Act — kasutajanimi on õige, kuid parool vale
        var kasutaja = teenus.LogiSisse("testkasutaja", "vale");

        // Assert — sisselogimine ebaõnnestub
        Assert.Null(kasutaja);
    }

    [Fact]
    public void LogiSisse_TundmatuKasutaja_TagastabNull()
    {
        // Act — sellist kasutajat andmebaasis ei ole
        var kasutaja = teenus.LogiSisse("puuduv", "salajane");

        // Assert — kasutajat ei leitud
        Assert.Null(kasutaja);
    }

    [Fact]
    public void LogiSisse_TuhikudNimeUmber_TagastabKasutaja()
    {
        // Act — kasutajanime ümber on liigsed tühikud
        var kasutaja = teenus.LogiSisse("  testkasutaja  ", "salajane");

        // Assert — tühikud eemaldatakse ja sisselogimine õnnestub
        Assert.NotNull(kasutaja);
        Assert.Equal("testkasutaja", kasutaja.Kasutajanimi);
    }

    public void Dispose()
    {
        // Vabastame ajutise andmebaasi ressursid
        db.Dispose();
        yhendus.Dispose();
    }
}