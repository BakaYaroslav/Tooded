using Tooded_2;

namespace ToodedTestid;

public class TellimuseKontrolliTests
{
    [Fact]
    public void Validate_TuhiKorv_ViskabErindi() => Assert.Throws<InvalidOperationException>(
        () => OrderValidation.Validate(Array.Empty<CartLine>(), new[] { TestiAndmed.Telefon() }));

    [Fact]
    public void Validate_KorduvadRead_ViskabErindi()
    {
        var p = TestiAndmed.Telefon();
        Assert.Throws<InvalidOperationException>(() => OrderValidation.Validate(new[] { new CartLine(p, 1), new CartLine(p, 1) }, new[] { p }));
    }

    [Theory]
    [InlineData(0)]
    [InlineData(-1)]
    public void Validate_ViganeKogus_ViskabErindi(int kogus)
    {
        var p = TestiAndmed.Telefon();
        Assert.Throws<InvalidOperationException>(() => OrderValidation.Validate(new[] { new CartLine(p, kogus) }, new[] { p }));
    }

    [Fact]
    public void Validate_PuuduvToode_ViskabErindi() => Assert.Throws<InvalidOperationException>(
        () => OrderValidation.Validate(new[] { new CartLine(TestiAndmed.Telefon(), 1) }, Array.Empty<ShopProduct>()));

    [Fact]
    public void Validate_HindMuutus_ViskabErindi()
    {
        var p = TestiAndmed.Telefon();
        Assert.Throws<InvalidOperationException>(() => OrderValidation.Validate(new[] { new CartLine(p, 1) }, new[] { p with { Price = 101m } }));
    }

    [Fact]
    public void Validate_LaoseisVahenes_ViskabErindi()
    {
        var p = TestiAndmed.Telefon();
        Assert.Throws<InvalidOperationException>(() => OrderValidation.Validate(new[] { new CartLine(p, 2) }, new[] { p with { Stock = 1 } }));
    }

    [Fact]
    public void Validate_TapneLaoseis_Labib()
    {
        var p = TestiAndmed.Telefon(kogus: 2);
        Assert.Null(Record.Exception(() => OrderValidation.Validate(new[] { new CartLine(p, 2) }, new[] { p })));
    }
}
