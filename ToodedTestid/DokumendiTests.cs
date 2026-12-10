using System.Globalization;
using System.Net.Mail;
using System.Text;
using Tooded_2;

namespace ToodedTestid;

[CollectionDefinition("Dokumendid", DisableParallelization = true)]
public class DokumendiKollektsioon { }

[Collection("Dokumendid")]
public class DokumendiTests : IDisposable
{
    private readonly string oldDirectory = Directory.GetCurrentDirectory();
    private readonly CultureInfo oldCulture = CultureInfo.CurrentCulture;
    private readonly CultureInfo oldUiCulture = CultureInfo.CurrentUICulture;
    private readonly string tempDirectory = Path.Combine(Path.GetTempPath(), "shoping67-doc-" + Guid.NewGuid().ToString("N"));

    public DokumendiTests()
    {
        Directory.CreateDirectory(tempDirectory);
        if (!OperatingSystem.IsWindows())
        {
            // Linuxi kontroll kasutab ainult testiprotsessis Liberation Sansi; Windows kasutab päris Arialit.
            string fonts = new[] { "/usr/share/fonts/truetype/liberation", "/usr/share/fonts/truetype/liberation2" }
                .First(p => File.Exists(Path.Combine(p, "LiberationSans-Regular.ttf")));
            File.Copy(Path.Combine(fonts, "LiberationSans-Regular.ttf"), Path.Combine(tempDirectory, "arial.ttf"));
            File.Copy(Path.Combine(fonts, "LiberationSans-Bold.ttf"), Path.Combine(tempDirectory, "arialbd.ttf"));
            Directory.SetCurrentDirectory(tempDirectory);
        }
    }

    private static ShopProduct NimegaToode(string name, int id = 1, decimal hind = 100m)
    {
        var product = TestiAndmed.Telefon(id, hind);
        // Tühja tõlke korral kasutab DisplayName just testis määratud nime.
        return product with { Name = name, Details = product.Details with { Name = new() } };
    }

    private static ShopOrder Tellimus(string language = "et-EE") => new(
        "TEST-42", TestiAndmed.Now, new[]
        {
            new CartLine(NimegaToode("Kõrvaklapid ÕÄÖÜ Наушники", hind: 123.45m), 2)
        })
    { CustomerEmail = "ostja@example.com", CultureName = language };

    [Theory]
    [InlineData("et-EE", "MAKSTUD", "246,90")]
    [InlineData("en-US", "PAID", "246.90")]
    [InlineData("ru-RU", "ОПЛАЧЕНО", "246,90")]
    public void Create_PdfSisaldabTellimustSummatJaUnicodeTeksti(string language, string paid, string amount)
    {
        byte[] bytes = OrderPdf.Create(Tellimus(language));
        Assert.Equal("%PDF-", Encoding.ASCII.GetString(bytes, 0, 5));
        using var pdf = UglyToad.PdfPig.PdfDocument.Open(bytes);
        string text = pdf.GetPage(1).Text;
        Assert.Equal(1, pdf.NumberOfPages);
        Assert.Contains("TEST-42", text);
        Assert.Contains(paid, text);
        Assert.Contains(amount, text);
        Assert.Contains("ÕÄÖÜ", text);
        Assert.Contains("Наушники", text);
        Assert.Contains("€", text);
    }

    [Fact]
    public void Create_PikkTellimus_JatkubMitmelLehel()
    {
        var order = Tellimus() with { Lines = Enumerable.Range(1, 80).Select(i =>
            new CartLine(NimegaToode("Toode " + i + " " + new string('A', 100), id: i), 1)).ToArray() };
        using var pdf = UglyToad.PdfPig.PdfDocument.Open(OrderPdf.Create(order));
        Assert.True(pdf.NumberOfPages > 1);
        string text = string.Join(" ", pdf.GetPages().Select(p => p.Text));
        Assert.Contains("Toode 1", text);
        Assert.Contains("Toode 80", text);
        Assert.Contains("8000", text);
    }

    [Fact]
    public void Html_TootenimeErisumbolid_OnKodeeritud()
    {
        var p = NimegaToode("<script>alert(1)</script>&");
        var order = Tellimus() with { Number = "<ORDER>", Lines = new[] { new CartLine(p, 1) } };
        string html = OrderEmail.Html(order);
        Assert.DoesNotContain("<script>", html);
        Assert.Contains("&lt;script&gt;", html);
        Assert.Contains("&lt;ORDER&gt;", html);
    }

    [Fact]
    public void Create_KirjalOnParsisLoetavPdfManus()
    {
        using var message = OrderMailMessage.Create(Tellimus(), new MailSettings { SenderEmail = "saatja@example.com" });
        var attachment = Assert.Single(message.Attachments);
        Assert.Equal("application/pdf", attachment.ContentType.MediaType);
        Assert.EndsWith(".pdf", attachment.Name);
        using var smtp = new SmtpClient
        {
            DeliveryMethod = SmtpDeliveryMethod.SpecifiedPickupDirectory,
            PickupDirectoryLocation = tempDirectory
        };
        // Kirjutame MIME-faili kettale; võrguühendust ei avata.
        smtp.Send(message);
        string mime = File.ReadAllText(Assert.Single(Directory.GetFiles(tempDirectory, "*.eml")));
        Assert.Contains("application/pdf", mime);
        Assert.Contains("JVBERi0", mime);
        attachment.ContentStream.Position = 0;
        using var pdf = UglyToad.PdfPig.PdfDocument.Open(attachment.ContentStream);
        Assert.Contains("246,90", pdf.GetPage(1).Text);
    }

    [Fact]
    public void FileName_TellimuseNumber_EiSisaldaKaustateed()
    {
        string file = OrderPdf.FileName(Tellimus() with { Number = "../../arve:<test>" });
        Assert.DoesNotContain("/", file);
        Assert.DoesNotContain("\\", file);
        Assert.DoesNotContain(":", file);
        Assert.EndsWith(".pdf", file);
    }

    [Fact]
    public void Html_TellimuseKeel_EiMuudaKasutajaliideseKeelt()
    {
        CultureInfo.CurrentCulture = CultureInfo.CurrentUICulture = CultureInfo.GetCultureInfo("et-EE");
        Assert.Contains("Payment successful!", OrderEmail.Html(Tellimus("en-US")));
        Assert.Equal("et-EE", CultureInfo.CurrentCulture.Name);
        Assert.Equal("et-EE", CultureInfo.CurrentUICulture.Name);
    }

    [Fact]
    public void ValidAddress_Reavahetus_EiOleLubatud()
    {
        Assert.False(OrderEmail.ValidAddress("ostja@example.com\r\nBcc: teine@example.com"));
        Assert.True(OrderEmail.ValidAddress("  ostja+test@example.com  "));
    }

    [Fact]
    public void ExpectedDelivery_OnNeliteistPaevaParastTellimust()
    {
        var order = Tellimus();
        Assert.Equal(DateOnly.FromDateTime(order.Created.LocalDateTime).AddDays(14), order.ExpectedDelivery);
        Assert.Equal(246.90m, order.Total);
    }

    public void Dispose()
    {
        CultureInfo.CurrentCulture = oldCulture;
        CultureInfo.CurrentUICulture = oldUiCulture;
        Directory.SetCurrentDirectory(oldDirectory);
        Directory.Delete(tempDirectory, true);
    }
}
