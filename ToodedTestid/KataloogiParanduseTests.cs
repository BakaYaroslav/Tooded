using Tooded_2;

namespace ToodedTestid;

public class KataloogiParanduseTests
{
    [Fact]
    public void Reconcile_VanaNaidistoode_PeidetakseJaVabastabImpordivotme()
    {
        var p = TestiAndmed.Telefon();
        var config = new ShopConfiguration();
        config.Products[1] = p.Details with { SourceKey = "ref:1" };
        config.ImportedKeys["ref:1"] = 1;
        CatalogRepair.Reconcile(config, new Dictionary<int, string> { [1] = p.Name }, Array.Empty<ShopProduct>());
        Assert.False(config.Products[1].Visible);
        Assert.False(config.ImportedKeys.ContainsKey("ref:1"));
    }

    [Fact]
    public void Reconcile_PildiUuendus_SailitabAdministraatoriKirjelduse()
    {
        var p = TestiAndmed.Telefon();
        var config = new ShopConfiguration();
        config.Products[1] = p.Details with { Description = new("Administraatori kirjeldus") };
        var uus = p with { Details = p.Details with { PhotoUrl = "https://example.com/new.png" } };
        CatalogRepair.Reconcile(config, new Dictionary<int, string> { [1] = p.Name }, new[] { uus });
        Assert.Equal("https://example.com/new.png", config.Products[1].PhotoUrl);
        Assert.Equal("Administraatori kirjeldus", config.Products[1].Description.Et);
    }

    [Fact]
    public void Reconcile_ApiIdentiteetEiVastaNimele_Peidetakse()
    {
        var p = TestiAndmed.Telefon();
        p = p with { Details = p.Details with { SourceKey = "dummyjson:1" } };
        var config = new ShopConfiguration();
        config.Products[1] = p.Details;
        config.ImportedKeys[p.Details.SourceKey] = 1;
        CatalogRepair.Reconcile(config, new Dictionary<int, string> { [1] = "Muu mudel" }, new[] { p });
        Assert.False(config.Products[1].Visible);
        Assert.False(config.ImportedKeys.ContainsKey(p.Details.SourceKey));
    }
}
