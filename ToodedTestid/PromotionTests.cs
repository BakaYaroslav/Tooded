using Tooded_2;
using Xunit;

namespace ToodedTestid;

public class PromotionTests
{
    [Theory]
    [InlineData(0)]
    [InlineData(20)]
    [InlineData(90)]
    public void Validate_LubatudProtsent_EiViskaErindit(int protsent)
    {
        // Arrange — loome korrektse pealkirjaga kampaania
        var kampaania = new Promotion
        {
            Title = new CatalogText(Et: "Testkampaania"),
            Percent = protsent
        };

        // Act — käivitame kontrolli ja püüame võimaliku erindi
        var viga = Record.Exception(() => kampaania.Validate());

        // Assert — lubatud protsent ei tekita viga
        Assert.Null(viga);
    }

    [Theory]
    [InlineData(-1)]
    [InlineData(91)]
    [InlineData(100)]
    public void Validate_ValeProtsent_ViskabErindi(int protsent)
    {
        // Arrange — loome keelatud protsendiga kampaania
        var kampaania = new Promotion
        {
            Title = new CatalogText(Et: "Testkampaania"),
            Percent = protsent
        };

        // Act ja Assert — kontroll peab viskama erindi
        Assert.Throws<InvalidOperationException>(
            () => kampaania.Validate());
    }
}