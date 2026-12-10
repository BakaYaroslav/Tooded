using Moq;
using Tooded_2;

namespace ToodedTestid;

public class OstuvooKordusteTests
{
    private static Mock<IShopStore> Pood()
    {
        var pood = new Mock<IShopStore>();
        pood.Setup(p => p.Checkout(It.IsAny<IReadOnlyList<CartLine>>()))
            .Returns((IReadOnlyList<CartLine> read) => ShopOrder.Create(read));
        return pood;
    }

    private static ShoppingCart Korv()
    {
        var korv = new ShoppingCart();
        korv.Add(TestiAndmed.Telefon(), 1);
        return korv;
    }

    [Fact]
    public async Task PayAsync_TeineMaksmine_EiVormistaUutOstu()
    {
        var pood = Pood();
        var flow = new CheckoutFlow(pood.Object, _ => Task.CompletedTask);
        var korv = Korv();
        await flow.PayAsync(korv, "ostja@example.com");
        await Assert.ThrowsAsync<InvalidOperationException>(() => flow.PayAsync(korv, "ostja@example.com"));
        pood.Verify(p => p.Checkout(It.IsAny<IReadOnlyList<CartLine>>()), Times.Once());
    }

    [Fact]
    public async Task PayAsync_SamaaegneKlopp_EiKordaOstu()
    {
        // Juhime asünkroonset saatmist signaalidega, mitte ooteaja oletamisega.
        var saatmineAlgas = new TaskCompletionSource(TaskCreationOptions.RunContinuationsAsynchronously);
        var lopetaSaatmine = new TaskCompletionSource(TaskCreationOptions.RunContinuationsAsynchronously);
        var pood = Pood();
        var flow = new CheckoutFlow(pood.Object, async _ =>
        {
            saatmineAlgas.SetResult();
            await lopetaSaatmine.Task;
        });
        var korv = Korv();
        var esimene = flow.PayAsync(korv, "ostja@example.com");
        try
        {
            await saatmineAlgas.Task.WaitAsync(TimeSpan.FromSeconds(10));
            Assert.True(flow.InProgress);
            await Assert.ThrowsAsync<InvalidOperationException>(() => flow.PayAsync(korv, "ostja@example.com"));
        }
        finally
        {
            lopetaSaatmine.TrySetResult();
            await esimene;
        }
        Assert.False(flow.InProgress);
        pood.Verify(p => p.Checkout(It.IsAny<IReadOnlyList<CartLine>>()), Times.Once());
    }

    [Fact]
    public async Task PayAsync_PoeViga_SailitabKorviJaEiSaadaKirja()
    {
        var pood = Pood();
        pood.Setup(p => p.Checkout(It.IsAny<IReadOnlyList<CartLine>>())).Throws(new InvalidOperationException("Testviga"));
        var saatja = new Mock<Func<ShopOrder, Task>>();
        var flow = new CheckoutFlow(pood.Object, saatja.Object);
        var korv = Korv();
        await Assert.ThrowsAsync<InvalidOperationException>(() => flow.PayAsync(korv, "ostja@example.com"));
        Assert.Single(korv.Lines);
        Assert.Null(flow.Result);
        Assert.False(flow.InProgress);
        saatja.Verify(s => s(It.IsAny<ShopOrder>()), Times.Never());
    }

    [Fact]
    public async Task RetryEmailAsync_IlmaTellimuseta_EiSaada()
    {
        var saatja = new Mock<Func<ShopOrder, Task>>();
        var flow = new CheckoutFlow(Pood().Object, saatja.Object);
        await Assert.ThrowsAsync<InvalidOperationException>(flow.RetryEmailAsync);
        saatja.Verify(s => s(It.IsAny<ShopOrder>()), Times.Never());
    }

    [Fact]
    public async Task RetryEmailAsync_JubaSaadetud_EiSaadaUuesti()
    {
        var saatja = new Mock<Func<ShopOrder, Task>>();
        saatja.Setup(s => s(It.IsAny<ShopOrder>())).Returns(Task.CompletedTask);
        var flow = new CheckoutFlow(Pood().Object, saatja.Object);
        await flow.PayAsync(Korv(), "ostja@example.com");
        var tulemus = await flow.RetryEmailAsync();
        Assert.True(tulemus.EmailSent);
        saatja.Verify(s => s(It.IsAny<ShopOrder>()), Times.Once());
    }

    [Fact]
    public async Task PayAsync_EmailiAareTuhikud_Eemaldatakse()
    {
        var flow = new CheckoutFlow(Pood().Object, _ => Task.CompletedTask);
        var tulemus = await flow.PayAsync(Korv(), "  ostja@example.com  ");
        Assert.Equal("ostja@example.com", tulemus.Order.CustomerEmail);
    }
}
