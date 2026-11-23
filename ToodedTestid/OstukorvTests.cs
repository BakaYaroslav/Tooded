using Tooded_2;
using Xunit;

namespace ToodedTestid;

public class OstukorvTests
{
    [Fact]
    public void Add_UusToode_LisabReaOigeKogusega()
    {
        // Arrange — loome tühja ostukorvi ja toote
        var korv = new ShoppingCart();

        var toode = new ShopProduct
        {
            Id = 1,
            Name = "Telefon",
            Price = 100m,
            Stock = 10
        };

        // Act — lisame ostukorvi kaks telefoni
        korv.Add(toode, 2);

        // Assert — korvis on üks rida ja selle kogus on kaks
        Assert.Single(korv.Lines);
        Assert.Equal(2, korv.Lines[0].Quantity);
    }

    [Fact]
    public void Add_SamaToodeKaksKorda_LiidabKogused()
    {
        // Arrange — loome ostukorvi ja toote
        var korv = new ShoppingCart();

        var toode = new ShopProduct
        {
            Id = 1,
            Name = "Telefon",
            Price = 100m,
            Stock = 10
        };

        // Act — lisame sama toodet kaks korda
        korv.Add(toode, 2);
        korv.Add(toode, 3);

        // Assert — üks tooterida, kokku viis telefoni
        Assert.Single(korv.Lines);
        Assert.Equal(5, korv.Lines[0].Quantity);
    }
    [Fact]
    public void Total_KaksErinevatToodet_LiidabSummad()
    {
        // Arrange — loome ostukorvi ja kaks erinevat toodet
        var korv = new ShoppingCart();

        var telefon = new ShopProduct
        {
            Id = 1,
            Name = "Telefon",
            Price = 100m,
            Stock = 10
        };

        var hiir = new ShopProduct
        {
            Id = 2,
            Name = "Hiir",
            Price = 25.50m,
            Stock = 10
        };

        korv.Add(telefon, 2);
        korv.Add(hiir, 3);

        // Act — loeme ostukorvi kogusumma
        decimal summa = korv.Total;

        // Assert — kontrollime kõigi toodete kogumaksumust
        Assert.Equal(276.50m, summa);
    }

    [Fact]
    public void Clear_TaidetudKorv_EemaldabKoikTooted()
    {
        // Arrange — lisame ostukorvi toote
        var korv = new ShoppingCart();

        var toode = new ShopProduct
        {
            Id = 1,
            Name = "Telefon",
            Price = 100m,
            Stock = 10
        };

        korv.Add(toode, 2);

        // Act — tühjendame ostukorvi
        korv.Clear();

        // Assert — korv on tühi ja kogusumma on null
        Assert.Empty(korv.Lines);
        Assert.Equal(0m, korv.Total);
    }

    [Fact]
    public void Total_UksRida_KorrutabHinnaKogusega()
    {
        // Arrange — loome toote ja kolme tootega ostukorvirea
        var toode = new ShopProduct
        {
            Id = 1,
            Name = "Hiir",
            Price = 25.50m,
            Stock = 10
        };

        var rida = new CartLine(toode, 3);

        // Act — loeme rea summa
        decimal summa = rida.Total;

        // Assert — kolm hiirt maksavad kokku 76,50 eurot
        Assert.Equal(76.50m, summa);
    }
}