using Microsoft.EntityFrameworkCore;
using Tooded_2;

namespace ToodedTestid;

public class TooteSalvestamiseTests : SqliteTest
{
    [Fact]
    public void Save_LisamineJaMuutmine_SailitabIdJaOmadused()
    {
        var details = TestiAndmed.Telefon().Details with { SourceKey = "" };
        int id = ProductService.Save(Db, null, details, 29.99m, 4, "photo.png");
        string source = ShopSettingsStore.Load(Db).Products[id].SourceKey;
        ProductService.Save(Db, id, details with { SourceKey = source, Specs = new() { ["ram"] = "16 GB" } }, 19.99m, 6, "uus.png");
        Db.ChangeTracker.Clear();
        var product = Assert.Single(Db.Toodetabel.ToList());
        Assert.Equal(id, product.Id);
        Assert.Equal(19.99m, product.Hind);
        Assert.Equal(6, product.Kogus);
        Assert.Equal("uus.png", product.Pilt);
        Assert.Equal("local:" + id, source);
        Assert.Equal("16 GB", ShopSettingsStore.Load(Db).Products[id].Specs["ram"]);
        Assert.Single(Db.Kategooriatabel.ToList());
    }

    [Theory]
    [InlineData(-1, 1)]
    [InlineData(1000001, 1)]
    [InlineData(10, -1)]
    [InlineData(10, 1000001)]
    public void Save_ViganeHindVoiKogus_EiKirjutaAndmeid(int hind, int kogus)
    {
        Assert.Throws<InvalidOperationException>(() => ProductService.Save(Db, null, TestiAndmed.Telefon().Details, hind, kogus, "photo.png"));
        Assert.Empty(Db.Toodetabel.ToList());
        Assert.Empty(Db.ShopSettings.ToList());
    }

    [Fact]
    public void Save_NahtavToodeIlmaPildita_EiSalvestu()
    {
        Assert.Throws<InvalidOperationException>(() => ProductService.Save(Db, null, TestiAndmed.Telefon().Details, 100, 1, ""));
        Assert.Empty(Db.Toodetabel.ToList());
    }

    [Fact]
    public void Save_TuhiNimi_EiSalvestu()
    {
        var details = TestiAndmed.Telefon().Details with { Name = new("  ") };
        Assert.Throws<InvalidOperationException>(() => ProductService.Save(Db, null, details, 100, 1, "photo.png"));
        Assert.Empty(Db.Toodetabel.ToList());
    }

    [Fact]
    public void Save_ValeSeadmetuup_EiSalvestu()
    {
        var details = TestiAndmed.Telefon().Details with { Kind = "food" };
        Assert.Throws<InvalidOperationException>(() => ProductService.Save(Db, null, details, 100, 1, "photo.png"));
    }

    [Fact]
    public void Save_MetaandmeteViga_TuhistabKoguLisamise()
    {
        // Käivitame vea pärast toote INSERT-i, et kontrollida tehingu tagasipööramist.
        Db.Database.ExecuteSqlRaw("CREATE TRIGGER RejectSettings BEFORE INSERT ON ShopSettings BEGIN SELECT RAISE(ABORT, 'testviga'); END;");
        Assert.Throws<DbUpdateException>(() => ProductService.Save(Db, null, TestiAndmed.Telefon().Details, 100, 1, "photo.png"));
        using var kontroll = NewContext();
        Assert.Empty(kontroll.Toodetabel.ToList());
        Assert.Empty(kontroll.Kategooriatabel.ToList());
    }
}
