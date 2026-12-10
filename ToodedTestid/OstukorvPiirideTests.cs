using Tooded_2;

namespace ToodedTestid;

public class OstukorvPiirideTests
{
    [Theory]
    [InlineData(0)]
    [InlineData(-1)]
    public void Add_MittepositiivneKogus_JatabKorviTuhjaks(int kogus)
    {
        var korv = new ShoppingCart();
        Assert.Throws<InvalidOperationException>(() => korv.Add(TestiAndmed.Telefon(), kogus));
        Assert.Empty(korv.Lines);
    }

    [Fact]
    public void Add_LaoseisuUletavKordus_SailitabVarasemaKoguse()
    {
        var toode = TestiAndmed.Telefon(kogus: 3);
        var korv = new ShoppingCart();
        korv.Add(toode, 2);
        // Ebaõnnestunud lisamine ei tohi varasemat kogust muuta.
        Assert.Throws<InvalidOperationException>(() => korv.Add(toode, 2));
        Assert.Equal(2, korv.Quantity(toode.Id));
    }

    [Fact]
    public void SetQuantity_Null_EemaldabAinultValitudToote()
    {
        var korv = new ShoppingCart();
        var esimene = TestiAndmed.Telefon();
        korv.Add(esimene, 2);
        korv.Add(TestiAndmed.Telefon(id: 2), 1);
        korv.SetQuantity(esimene, 0);
        Assert.Equal(2, Assert.Single(korv.Lines).Product.Id);
        Assert.Equal(100m, korv.Total);
    }

    [Fact]
    public void SetQuantity_TapneLaoseis_OnLubatud()
    {
        var korv = new ShoppingCart();
        korv.SetQuantity(TestiAndmed.Telefon(kogus: 3), 3);
        Assert.Equal(3, korv.Count);
    }

    [Fact]
    public void Remove_PuuduvId_EiMuudaKorvi()
    {
        var korv = new ShoppingCart();
        korv.Add(TestiAndmed.Telefon(), 2);
        korv.Remove(999);
        Assert.Single(korv.Lines);
        Assert.Equal(200m, korv.Total);
    }

    [Fact]
    public void Remove_ValitudToode_SailitabTeise()
    {
        var korv = new ShoppingCart();
        korv.Add(TestiAndmed.Telefon(), 2);
        korv.Add(TestiAndmed.Telefon(id: 2, hind: 25.50m), 1);
        korv.Remove(1);
        Assert.Equal(2, Assert.Single(korv.Lines).Product.Id);
        Assert.Equal(25.50m, korv.Total);
    }

    [Fact]
    public void Add_NegatiivneHind_EiLisaToodet()
    {
        var korv = new ShoppingCart();
        Assert.Throws<InvalidOperationException>(() => korv.Add(TestiAndmed.Telefon(hind: -1), 1));
        Assert.Empty(korv.Lines);
    }
}
