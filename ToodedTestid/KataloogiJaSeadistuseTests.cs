using System.Text.Json;
using Tooded_2;

namespace ToodedTestid;

public class KataloogiJaSeadistuseTests
{
    [Fact]
    public void Read_TuhiKataloog_EiOleLubatud() => Assert.Throws<InvalidDataException>(() => TechCatalog.Read("[]"));

    [Fact]
    public void Read_KorduvAllikavoti_EiOleLubatud()
    {
        var p = TestiAndmed.Telefon();
        Assert.Throws<InvalidDataException>(() => TechCatalog.Read(JsonSerializer.Serialize(new[] { p, p with { Id = 2 } })));
    }

    [Fact]
    public void Reference_KataloogSisaldabKolmeToetatudKategooriat()
    {
        var products = TechCatalog.Reference();
        Assert.NotEmpty(products);
        Assert.Equal(new[] { "accessories", "computers", "phones" }, products.Select(p => p.Details.Category).Distinct().OrderBy(x => x).ToArray());
        Assert.All(products, p => Assert.True(CatalogRules.IsTechnical(p)));
    }

    [Fact]
    public void Eligible_PeidetudJaValeKategooriaTooted_JaavadValja()
    {
        var p = TestiAndmed.Telefon();
        var products = new[]
        {
            p,
            p with { Id = 2, Details = p.Details with { Visible = false } },
            p with { Id = 3, Details = p.Details with { Category = "computers", Kind = "laptop" } }
        };
        Assert.Equal(1, Assert.Single(PromotionTargets.Eligible(products, "phones")).Id);
    }

    [Fact]
    public void Validate_KampaaniaTundmatuTooteVoti_ViskabErindi()
    {
        var offer = TestiAndmed.Kampaania() with { ProductKeys = "puuduv:1" };
        Assert.Throws<InvalidOperationException>(() => PromotionTargets.Validate(offer, new[] { TestiAndmed.Telefon() }));
    }

    [Fact]
    public void SerializeParse_SailitabTooteOmadusedJaKampaania()
    {
        var config = new ShopConfiguration { Initialized = true };
        config.Products[1] = TestiAndmed.Telefon().Details;
        config.Promotions.Add(TestiAndmed.Kampaania());
        config.ImportedKeys["test:1"] = 1;
        var loaded = ShopConfiguration.Parse(ShopConfiguration.Serialize(config));
        Assert.True(loaded.Initialized);
        Assert.Equal("128 GB", loaded.Products[1].Specs["storage"]);
        Assert.Equal("testkampaania", Assert.Single(loaded.Promotions).Id);
        Assert.Equal(1, loaded.ImportedKeys["test:1"]);
    }
}
