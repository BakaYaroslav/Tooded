using Tooded_2;

namespace ToodedTestid;

public class KasutajaLisatingimusteTests : SqliteTest
{
    [Fact]
    public void LogiSisse_ViganeSalvestatudRasi_EiKukutaTeenust()
    {
        Db.Kasutajatabel.Add(new Kasutaja { Kasutajanimi = "katki", ParoolHash = "vigane:räsi" });
        Db.SaveChanges();
        Assert.Null(new KasutajaTeenus(Db).LogiSisse("katki", "salajane"));
    }

    [Fact]
    public void LogiSisse_Klient_EiMuudaRolliAdministraatoriks()
    {
        Db.Kasutajatabel.Add(new Kasutaja { Kasutajanimi = "klient", ParoolHash = Parool.Hashi("salajane"), Roll = "Klient" });
        Db.SaveChanges();
        var kasutaja = new KasutajaTeenus(Db).LogiSisse("klient", "salajane");
        Assert.NotNull(kasutaja);
        Assert.Equal("Klient", kasutaja.Roll);
    }

    [Fact]
    public void LogiSisse_TuhiKasutajanimi_TagastabNull()
    {
        Assert.Null(new KasutajaTeenus(Db).LogiSisse("  ", "salajane"));
    }
}
