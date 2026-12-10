using Tooded_2;

namespace ToodedTestid;

public class FiltriLisatingimusteTests
{
    [Fact]
    public void Matches_PeidetudToode_EiSobi()
    {
        var p = TestiAndmed.Telefon();
        Assert.False(new CatalogFilter().Matches(p with { Details = p.Details with { Visible = false } }));
    }

    [Fact]
    public void Matches_ValeKategooria_EiSobi()
    {
        Assert.False(new CatalogFilter { Category = "computers" }.Matches(TestiAndmed.Telefon()));
    }

    [Fact]
    public void Matches_Otsing_EirabTahesuurustJaAareTuhikuid()
    {
        Assert.True(new CatalogFilter { Query = "  sAmSuNg  " }.Matches(TestiAndmed.Telefon()));
    }

    [Fact]
    public void Matches_OtsibKaOmadustest()
    {
        Assert.True(new CatalogFilter { Query = "128 GB" }.Matches(TestiAndmed.Telefon()));
        Assert.False(new CatalogFilter { Query = "512 GB" }.Matches(TestiAndmed.Telefon()));
    }

    [Fact]
    public void Matches_EriOmadused_TootavadJaTingimusena()
    {
        var filter = new CatalogFilter { Facets = new() { ["ram"] = new() { "8 GB" }, ["storage"] = new() { "128 GB" } } };
        Assert.True(filter.Matches(TestiAndmed.Telefon()));
        Assert.False((filter with { Facets = new() { ["ram"] = new() { "16 GB" }, ["storage"] = new() { "128 GB" } } }).Matches(TestiAndmed.Telefon()));
    }

    [Fact]
    public void Matches_SamaOmaduseValikud_TootavadVoiTingimusena()
    {
        var filter = new CatalogFilter { Facets = new() { ["ram"] = new() { "8 GB", "16 GB" } } };
        Assert.True(filter.Matches(TestiAndmed.Telefon()));
        var p = TestiAndmed.Telefon();
        Assert.False(filter.Matches(p with { Details = p.Details with { Specs = new() { ["ram"] = "32 GB" } } }));
    }

    [Fact]
    public void Matches_TuhiOmaduseValik_EiPiira()
    {
        Assert.True(new CatalogFilter { Facets = new() { ["ram"] = new() } }.Matches(TestiAndmed.Telefon()));
    }

    [Fact]
    public void Matches_MittetehnilineToode_EiSobi()
    {
        var p = TestiAndmed.Telefon();
        Assert.False(new CatalogFilter().Matches(p with { Details = p.Details with { Kind = "food" } }));
    }
}
