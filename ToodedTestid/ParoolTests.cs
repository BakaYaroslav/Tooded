using Tooded_2;
using Xunit;

namespace ToodedTestid;

public class ParoolTests
{
    [Fact]
    public void Hashi_Parool_EiSalvestaAvateksti()
    {
        // Loome parooli räsi
        string rasi = Parool.Hashi("salajane");

        // Räsi ei tohi sisaldada algset parooli
        Assert.NotEqual("salajane", rasi);
        Assert.DoesNotContain("salajane", rasi);
    }

    [Fact]
    public void Kontrolli_OigeParool_TagastabTrue()
    {
        // Valmistame ette salvestatud räsi
        string rasi = Parool.Hashi("salajane");

        // Õige parool peab sobima
        Assert.True(Parool.Kontrolli("salajane", rasi));
    }

    [Fact]
    public void Kontrolli_ValeParool_TagastabFalse()
    {
        string rasi = Parool.Hashi("salajane");

        // Suur algustäht muudab parooli
        Assert.False(Parool.Kontrolli("Salajane", rasi));
    }

    [Fact]
    public void Hashi_SamaParool_AnnabErinevadRasid()
    {
        // Loome samast paroolist kaks räsi
        string esimene = Parool.Hashi("salajane");
        string teine = Parool.Hashi("salajane");

        // Juhusliku soola tõttu peavad räsid erinema
        Assert.NotEqual(esimene, teine);
    }
}