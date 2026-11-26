using Moq;
using Tooded_2;
using Xunit;

namespace ToodedTestid;

public class CheckoutFlowTests
{
    [Fact]
    public async Task PayAsync_OigeEmail_SaadabKinnituseUheKorra()
    {
        // Arrange — loome ostukorvi
        var korv = new ShoppingCart();

        korv.Add(new ShopProduct
        {
            Id = 1,
            Name = "Telefon",
            Price = 100m,
            Stock = 10
        }, 1);

        // Asendame päris poe mock-objektiga
        var pood = new Mock<IShopStore>();

        pood.Setup(p => p.Checkout(It.IsAny<IReadOnlyList<CartLine>>()))
            .Returns((IReadOnlyList<CartLine> read) =>
                ShopOrder.Create(read));

        // Asendame e-kirja saatmise eduka testfunktsiooniga
        var saatja = new Mock<Func<ShopOrder, Task>>();

        saatja.Setup(saada => saada(It.IsAny<ShopOrder>()))
            .Returns(Task.CompletedTask);

        var teenus = new CheckoutFlow(pood.Object, saatja.Object);

        // Act — vormistame tellimuse
        var tulemus = await teenus.PayAsync(korv, "ostja@example.com");

        // Assert — saatmine õnnestus ja kasutati õiget aadressi
        Assert.True(tulemus.EmailSent);
        Assert.Equal("ostja@example.com", tulemus.Order.CustomerEmail);

        // Kinnituse saatmist kutsuti täpselt üks kord
        saatja.Verify(
            saada => saada(It.IsAny<ShopOrder>()),
            Times.Once());
    }

    [Theory]
    [InlineData("")]
    [InlineData("pole-aadress")]
    [InlineData("ostja@")]
    public async Task PayAsync_ValeEmail_EiSaadaKirja(string email)
    {
        // Arrange — loome tootega ostukorvi
        var korv = new ShoppingCart();

        korv.Add(new ShopProduct
        {
            Id = 1,
            Name = "Telefon",
            Price = 100m,
            Stock = 10
        }, 1);

        var pood = new Mock<IShopStore>();
        var saatja = new Mock<Func<ShopOrder, Task>>();

        var teenus = new CheckoutFlow(pood.Object, saatja.Object);

        // Act ja Assert — vale aadress peab põhjustama erindi
        await Assert.ThrowsAsync<InvalidOperationException>(
            () => teenus.PayAsync(korv, email));

        // Tellimust ei tohi vormistada
        pood.Verify(
            p => p.Checkout(It.IsAny<IReadOnlyList<CartLine>>()),
            Times.Never());

        // E-kirja saatmist ei tohi kutsuda
        saatja.Verify(
            saada => saada(It.IsAny<ShopOrder>()),
            Times.Never());

        // Toode peab ostukorvi alles jääma
        Assert.Single(korv.Lines);
    }

    [Fact]
    public async Task RetryEmailAsync_ParastSaatmisViga_EiKordaOstu()
    {
        // Arrange — loome ostukorvi
        var korv = new ShoppingCart();

        korv.Add(new ShopProduct
        {
            Id = 1,
            Name = "Telefon",
            Price = 100m,
            Stock = 10
        }, 1);

        var pood = new Mock<IShopStore>();

        pood.Setup(p => p.Checkout(It.IsAny<IReadOnlyList<CartLine>>()))
            .Returns((IReadOnlyList<CartLine> read) =>
                ShopOrder.Create(read));

        var saatja = new Mock<Func<ShopOrder, Task>>();

        // Esimene saatmine ebaõnnestub, teine õnnestub
        saatja.SetupSequence(saada => saada(It.IsAny<ShopOrder>()))
            .ThrowsAsync(new System.Net.Mail.SmtpException("Testviga"))
            .Returns(Task.CompletedTask);

        var teenus = new CheckoutFlow(pood.Object, saatja.Object);

        // Act — vormistame tellimuse, kuid kinnituse saatmine ebaõnnestub
        var esimene = await teenus.PayAsync(korv, "ostja@example.com");

        // Assert — tellimus on olemas, kuid kiri jäi saatmata
        Assert.False(esimene.EmailSent);
        Assert.Empty(korv.Lines);

        // Act — proovime saata sama tellimuse kinnituse uuesti
        var teine = await teenus.RetryEmailAsync();

        // Assert — kordussaatmine õnnestus ja tellimus jäi samaks
        Assert.True(teine.EmailSent);
        Assert.Equal(esimene.Order.Number, teine.Order.Number);

        pood.Verify(
            p => p.Checkout(It.IsAny<IReadOnlyList<CartLine>>()),
            Times.Once());

        saatja.Verify(
            saada => saada(It.IsAny<ShopOrder>()),
            Times.Exactly(2));
    }
}