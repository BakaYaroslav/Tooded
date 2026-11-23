using Tooded_2;
using Xunit;

namespace ToodedTestid;

public class PromotionEngineTests
{
    [Fact]
    public void soodus()
    {
        // Valmistame ette tooted ja nende oodatavad hinnad
        var cases = new[]
        {
        (Name: "Telefon", Category: "phones",
            Price: 100m, Expected: 80m),

        (Name: "Sülearvuti", Category: "computers",
            Price: 1000m, Expected: 800m),

        (Name: "Hiir", Category: "accessories",
            Price: 2.99m, Expected: 23.99m)
    };

        var now = new DateTimeOffset(
            2026, 11, 23, 12, 0, 0, TimeSpan.Zero);

        // Kampaania kehtib kõigile toodetele
        var promotion = new Promotion
        {
            Percent = 20m,
            Enabled = true,
            Starts = now.AddDays(-1),
            Ends = now.AddDays(1)
        };

        foreach (var item in cases)
        {
            // Loome järgmise testitava toote
            var product = new ShopProduct
            {
                Id = 1,
                Name = item.Name,
                Category = item.Category,
                Price = item.Price,
                Stock = 10,
                Details = new ProductDetails
                {
                    Category = item.Category,
                    SourceKey = "test:1"
                }
            };

            // Arvutame soodushinna
            var result = PromotionEngine.Apply(
                product, new[] { promotion }, now);

            // Võrdleme tulemust oodatava hinnaga
            Assert.Equal(item.Expected, result.Price);
        }
    }
}