using Tooded_2;

namespace ToodedTestid;

public class ParooliVorminguTests
{
    [Theory]
    [InlineData("")]
    [InlineData(":")]
    [InlineData("AQID:AQID")]
    public void Kontrolli_PuudulikVoiValePikkusegaRasi_TagastabFalse(string salvestatud)
    {
        // Ka vigase kuju ja pikkusega räsid tuleb ohutult tagasi lükata.
        Assert.False(Parool.Kontrolli("salajane", salvestatud));
    }
}
