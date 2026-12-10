using Tooded_2;

namespace ToodedTestid;

public class DemopoeTests
{
    [Fact]
    public void Checkout_VahendabAinultOstetudTooteLaoseisu()
    {
        using var store = new DemoShopStore(new[] { TestiAndmed.Telefon(), TestiAndmed.Telefon(id: 2) });
        var product = store.GetProducts().Single(p => p.Id == 1);
        var order = store.Checkout(new[] { new CartLine(product, 2) });
        Assert.Equal(200m, order.Total);
        Assert.Equal(3, store.GetProducts().Single(p => p.Id == 1).Stock);
        Assert.Equal(5, store.GetProducts().Single(p => p.Id == 2).Stock);
    }

    [Fact]
    public void Checkout_PeidetudToode_EiOleOstetav()
    {
        var p = TestiAndmed.Telefon();
        using var store = new DemoShopStore(new[] { p with { Details = p.Details with { Visible = false } } });
        Assert.Throws<InvalidOperationException>(() => store.Checkout(new[] { new CartLine(p, 1) }));
        Assert.Equal(5, Assert.Single(store.GetProducts()).Stock);
    }

    [Fact]
    public async Task Checkout_KaksSamaaegsetOstjat_AinultUksSaabViimaseToote()
    {
        var product = TestiAndmed.Telefon(kogus: 1);
        using var store = new DemoShopStore(new[] { product });
        using var barrier = new Barrier(2);
        Task<bool> Osta() => Task.Run(() =>
        {
            if (!barrier.SignalAndWait(TimeSpan.FromSeconds(10)))
                throw new TimeoutException("Testi osapooled ei alustanud õigel ajal.");
            try { store.Checkout(new[] { new CartLine(product, 1) }); return true; }
            catch (InvalidOperationException) { return false; }
        });
        bool[] tulemused = await Task.WhenAll(Osta(), Osta()).WaitAsync(TimeSpan.FromSeconds(15));
        Assert.Single(tulemused, x => x);
        Assert.Single(tulemused, x => !x);
        Assert.Equal(0, Assert.Single(store.GetProducts()).Stock);
    }
}
