using Tooded_2;

namespace ToodedTestid;

public class KampaaniaPiirideTests
{
    [Theory]
    [InlineData(-1, false)]
    [InlineData(0, true)]
    [InlineData(59, true)]
    [InlineData(60, false)]
    public void Active_AlgusJaLopp_KontrollibTapsetHetke(int sekund, bool oodatud)
    {
        var offer = TestiAndmed.Kampaania() with
        {
            Starts = TestiAndmed.Now, Ends = TestiAndmed.Now.AddSeconds(60)
        };
        Assert.Equal(oodatud, offer.Active(TestiAndmed.Now.AddSeconds(sekund)));
    }

    [Theory]
    [InlineData("")]
    [InlineData("   ")]
    public void Validate_TuhiPealkiri_ViskabErindi(string nimi)
    {
        var offer = TestiAndmed.Kampaania() with { Title = new(nimi) };
        Assert.Throws<InvalidOperationException>(offer.Validate);
    }

    [Theory]
    [InlineData(0)]
    [InlineData(-1)]
    public void Validate_LoppEiOleParastAlgust_ViskabErindi(int sekund)
    {
        var offer = TestiAndmed.Kampaania() with
        {
            Starts = TestiAndmed.Now, Ends = TestiAndmed.Now.AddSeconds(sekund)
        };
        Assert.Throws<InvalidOperationException>(offer.Validate);
    }

    [Fact]
    public void Validate_TundmatuKategooria_ViskabErindi()
    {
        var offer = TestiAndmed.Kampaania() with { Category = "food" };
        Assert.Throws<InvalidOperationException>(offer.Validate);
    }

    [Theory]
    [InlineData("keelatud")]
    [InlineData("tulevikus")]
    [InlineData("loppes")]
    public void Apply_MittekehtivKampaania_TaastabAlghinna(string olukord)
    {
        var offer = TestiAndmed.Kampaania();
        offer = olukord switch
        {
            "keelatud" => offer with { Enabled = false },
            "tulevikus" => offer with { Starts = TestiAndmed.Now.AddSeconds(1) },
            _ => offer with { Ends = TestiAndmed.Now }
        };
        var toode = TestiAndmed.Telefon(hind: 80) with { OriginalPrice = 100m, PromotionId = offer.Id };
        var tulemus = PromotionEngine.Apply(toode, new[] { offer }, TestiAndmed.Now);
        Assert.Equal(100m, tulemus.Price);
        Assert.Null(tulemus.PromotionId);
    }

    [Fact]
    public void Apply_KorduvRakendamine_EiLiidaSoodustusi()
    {
        var offers = new[] { TestiAndmed.Kampaania() };
        var esimene = PromotionEngine.Apply(TestiAndmed.Telefon(), offers, TestiAndmed.Now);
        var teine = PromotionEngine.Apply(esimene, offers, TestiAndmed.Now);
        Assert.Equal(80m, teine.Price);
        Assert.Equal(100m, teine.OriginalPrice);
    }

    [Fact]
    public void Apply_PooleSendiYmardus_YmardabUles()
    {
        var offer = TestiAndmed.Kampaania() with { Percent = 50 };
        var tulemus = PromotionEngine.Apply(TestiAndmed.Telefon(hind: 10.01m), new[] { offer }, TestiAndmed.Now);
        Assert.Equal(5.01m, tulemus.Price);
    }

    [Fact]
    public void Matches_KategooriaJaTooteVoti_MolemadPeavadSobima()
    {
        var product = TestiAndmed.Telefon();
        var offer = TestiAndmed.Kampaania() with { Category = "phones", ProductKeys = " TEST:1, , test:2 " };
        Assert.True(offer.Matches(product));
        Assert.False((offer with { Category = "computers" }).Matches(product));
        Assert.False((offer with { ProductKeys = "test:3" }).Matches(product));
    }
}
