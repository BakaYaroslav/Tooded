using Tooded_2;

namespace ToodedTestid;

public class SisuKeeleTests
{
    [Theory]
    [InlineData("et-EE", "Telefon")]
    [InlineData("en-US", "Phone")]
    [InlineData("ru-RU", "Телефон")]
    public void Value_ValitudKeel_TagastabVastavaTeksti(string keel, string oodatud)
    {
        using var culture = new DocumentCulture(keel);
        Assert.Equal(oodatud, new CatalogText("Telefon", "Phone", "Телефон").Value);
    }

    [Fact]
    public void Value_PuuduvTolge_KasutabEestikeelsetTeksti()
    {
        using var culture = new DocumentCulture("en-US");
        Assert.Equal("Telefon", new CatalogText("Telefon").Value);
    }
}
