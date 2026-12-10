using Tooded_2;

namespace ToodedTestid;

public class ParooliRegressiooniTests
{
    [Theory]
    [InlineData("vigane:räsi")]
    [InlineData("%%%:AQID")]
    public void Kontrolli_ViganeBase64_TagastabFalse(string salvestatud)
    {
        // Vigane andmebaasikirje ei tohi sisselogimist erindiga katkestada.
        Assert.False(Parool.Kontrolli("salajane", salvestatud));
    }
}

public class HinnaRegressiooniTests : SqliteTest
{
    [Fact]
    public void Save_SuurLubatudHind_SailitabSendid()
    {
        // Kontrollime lubatud hinnavahemiku ülemise otsa senditäpsust.
        var details = TestiAndmed.Telefon().Details;
        int id = ProductService.Save(Db, null, details, 999999.99m, 1, "image.png");
        Db.ChangeTracker.Clear();
        var toode = Db.Toodetabel.Single(p => p.Id == id);
        Assert.Equal(999999.99m, (decimal)toode.Hind);
    }
}
