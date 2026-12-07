using Tooded_2;
using Xunit;

namespace ToodedTestid;

public class CatalogFilterTests
{
    [Fact]
    public void Matches_ValitudRtx4070_EiKaasaRtx4070Ti()
    {
        // Arrange — loome kahe erineva videokaardiga arvutid
        var arvuti = new ShopProduct
        {
            Id = 1,
            Name = "Arvuti RTX 4070",
            Price = 1000m,
            Details = new ProductDetails
            {
                Category = "computers",
                Kind = "desktop",
                Specs = new() { ["gpu"] = "RTX 4070" }
            }
        };

        var teineArvuti = arvuti with
        {
            Id = 2,
            Name = "Arvuti RTX 4070 Ti",
            Details = arvuti.Details with
            {
                Specs = new() { ["gpu"] = "RTX 4070 Ti" }
            }
        };

        // Valime külgmenüüst ainult RTX 4070
        var filter = new CatalogFilter
        {
            Category = "computers",
            Facets = new()
            {
                ["gpu"] = new() { "RTX 4070" }
            }
        };

        // Act ja Assert — sobib ainult täpselt valitud videokaart
        Assert.True(filter.Matches(arvuti));
        Assert.False(filter.Matches(teineArvuti));
    }

    [Fact]
    public void Matches_LaostOtsasToode_SoltubLaoseisuFiltrist()
    {
        // Arrange — telefon on laost otsas
        var toode = new ShopProduct
        {
            Name = "Telefon",
            Price = 100m,
            Stock = 0,
            Details = new ProductDetails
            {
                Category = "phones",
                Kind = "phone"
            }
        };

        var filter = new CatalogFilter { InStock = true };

        // Act ja Assert — laoseisu filter peidab toote
        Assert.False(filter.Matches(toode));

        // Ilma laoseisu filtrita peab sama toode sobima
        var ilmaLaoseisuta = filter with { InStock = false };
        Assert.True(ilmaLaoseisuta.Matches(toode));
    }

    [Fact]
    public void Matches_Hinnavahemik_KontrollibPiire()
    {
        // Arrange — valime hinnavahemiku 100–500 eurot
        var filter = new CatalogFilter
        {
            Minimum = 100m,
            Maximum = 500m
        };

        var toode = new ShopProduct
        {
            Name = "Telefon",
            Price = 100m,
            Details = new ProductDetails
            {
                Category = "phones",
                Kind = "phone"
            }
        };

        // Act ja Assert — piirhinnad sobivad
        Assert.True(filter.Matches(toode));
        Assert.True(filter.Matches(toode with { Price = 500m }));

        // Ühe sendi võrra piiridest väljas olevad hinnad ei sobi
        Assert.False(filter.Matches(toode with { Price = 99.99m }));
        Assert.False(filter.Matches(toode with { Price = 500.01m }));
    }

    [Fact]
    public void Apply_MituKampaaniat_ValibSuurimaSoodustuse()
    {
        // Arrange — loome toote ning 10% ja 20% kampaaniad
        var now = new DateTimeOffset(
            2026, 12, 7, 12, 0, 0, TimeSpan.Zero);

        var toode = new ShopProduct
        {
            Name = "Telefon",
            Price = 100m
        };

        var vaiksem = new Promotion
        {
            Id = "allahindlus10",
            Percent = 10m,
            Starts = now.AddDays(-1),
            Ends = now.AddDays(1)
        };

        var suurem = vaiksem with
        {
            Id = "allahindlus20",
            Percent = 20m
        };

        // Act — rakendame mõlemat kampaaniat sisaldava valiku
        var tulemus = PromotionEngine.Apply(
            toode, new[] { vaiksem, suurem }, now);

        // Assert — valitakse 20%, soodustusi ei liideta
        Assert.Equal(80m, tulemus.Price);
        Assert.Equal("allahindlus20", tulemus.PromotionId);
    }

    [Fact]
    public void Apply_VordneSoodustus_ValibVaiksemaPositsiooni()
    {
        // Arrange — mõlemad kampaaniad annavad 20% soodustust
        var now = new DateTimeOffset(
            2026, 12, 7, 12, 0, 0, TimeSpan.Zero);

        var toode = new ShopProduct
        {
            Name = "Telefon",
            Price = 100m
        };

        var tagumine = new Promotion
        {
            Id = "positsioon5",
            Percent = 20m,
            Position = 5,
            Starts = now.AddDays(-1),
            Ends = now.AddDays(1)
        };

        var eesmine = tagumine with
        {
            Id = "positsioon1",
            Position = 1
        };

        // Act — kõrgema prioriteediga kampaania on loendis teine
        var tulemus = PromotionEngine.Apply(
            toode, new[] { tagumine, eesmine }, now);

        // Assert — väiksem positsioon peab võitma
        Assert.Equal("positsioon1", tulemus.PromotionId);
        Assert.Equal(80m, tulemus.Price);
    }
}

