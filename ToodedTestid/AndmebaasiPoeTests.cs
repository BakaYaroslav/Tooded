using Microsoft.EntityFrameworkCore;
using Tooded_2;

namespace ToodedTestid;

public class AndmebaasiPoeTests : SqliteTest
{
    private DatabaseShopStore Pood() => new(NewContext,
        () => new CatalogDownload(new[] { TestiAndmed.Telefon() }, "DemoCatalogStatus"));

    [Fact]
    public void GetProducts_KorduvImport_EiTaastaMuudetudHindaEgaLaoseisu()
    {
        using var pood = Pood();
        int id = Assert.Single(pood.GetProducts()).Id;
        var row = Db.Toodetabel.Single(p => p.Id == id);
        row.Hind = 75.99m;
        row.Kogus = 2;
        Db.SaveChanges();
        using var teine = Pood();
        var toode = Assert.Single(teine.GetProducts());
        Assert.Equal(75.99m, toode.Price);
        Assert.Equal(2, toode.Stock);
        Assert.Single(Db.Toodetabel.AsNoTracking().ToList());
    }

    [Fact]
    public void Checkout_VahendabLaoseisuJaSalvestabMuugi()
    {
        using var pood = Pood();
        var toode = Assert.Single(pood.GetProducts());
        var tellimus = pood.Checkout(new[] { new CartLine(toode, 2) });
        using var kontroll = NewContext();
        Assert.Equal(3, kontroll.Toodetabel.Single().Kogus);
        var muuk = Assert.Single(kontroll.Muugitabel.ToList());
        Assert.Equal(2, muuk.Kogus);
        Assert.Equal(200m, muuk.Summa);
        Assert.Equal(200m, tellimus.Total);
    }

    [Theory]
    [InlineData("hind")]
    [InlineData("laoseis")]
    public void Checkout_AegunudKorv_EiMuudaAndmeid(string muutus)
    {
        using var pood = Pood();
        var toode = Assert.Single(pood.GetProducts());
        var row = Db.Toodetabel.Single();
        if (muutus == "hind") row.Hind = 101m;
        else row.Kogus = 0;
        Db.SaveChanges();
        Assert.Throws<InvalidOperationException>(() => pood.Checkout(new[] { new CartLine(toode, 1) }));
        using var kontroll = NewContext();
        Assert.Empty(kontroll.Muugitabel.ToList());
        Assert.Equal(muutus == "hind" ? 5 : 0, kontroll.Toodetabel.Single().Kogus);
    }

    [Fact]
    public void Checkout_MuugiSalvestamiseViga_TaastabLaoseisu()
    {
        using var pood = Pood();
        var toode = Assert.Single(pood.GetProducts());
        Db.Database.ExecuteSqlRaw("CREATE TRIGGER RejectSale BEFORE INSERT ON Muugitabel BEGIN SELECT RAISE(ABORT, 'testviga'); END;");
        Assert.Throws<DbUpdateException>(() => pood.Checkout(new[] { new CartLine(toode, 1) }));
        using var kontroll = NewContext();
        Assert.Equal(5, kontroll.Toodetabel.Single().Kogus);
        Assert.Empty(kontroll.Muugitabel.ToList());
    }

    [Fact]
    public void DeleteProduct_SailitabMuugiJaEiImpordiToodetUuesti()
    {
        using var pood = Pood();
        var toode = Assert.Single(pood.GetProducts());
        pood.Checkout(new[] { new CartLine(toode, 1) });
        var config = ShopSettingsStore.Load(Db);
        config.Promotions.Add(TestiAndmed.Kampaania() with { ProductKeys = toode.Details.SourceKey });
        ShopSettingsStore.Save(Db, config);
        Assert.True(ShopSettingsStore.DeleteProduct(Db, toode.Id));
        using var teine = Pood();
        Assert.Empty(teine.GetProducts());
        using var kontroll = NewContext();
        Assert.Single(kontroll.Muugitabel.ToList());
        Assert.False(ShopSettingsStore.Load(kontroll).Promotions.Single(p => p.Id == "testkampaania").Enabled);
        Assert.False(ShopSettingsStore.DeleteProduct(kontroll, toode.Id));
    }

    [Fact]
    public void DeleteProduct_MetaandmeteViga_TaastabToote()
    {
        using var pood = Pood();
        var toode = Assert.Single(pood.GetProducts());
        Db.Database.ExecuteSqlRaw("CREATE TRIGGER RejectSettings BEFORE UPDATE ON ShopSettings BEGIN SELECT RAISE(ABORT, 'testviga'); END;");
        Assert.Throws<DbUpdateException>(() => ShopSettingsStore.DeleteProduct(Db, toode.Id));
        using var kontroll = NewContext();
        Assert.Single(kontroll.Toodetabel.ToList());
        Assert.True(ShopSettingsStore.Load(kontroll).Products.ContainsKey(toode.Id));
    }
}
