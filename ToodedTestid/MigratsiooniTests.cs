using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Infrastructure;
using Microsoft.EntityFrameworkCore.Migrations;
using Tooded_2;

namespace ToodedTestid;

public class MigratsiooniTests
{
    [Fact]
    public void Mudel_VastabViimaseleMigratsioonile()
    {
        using var db = new AppDbContext();
        // Mudelivõrdlus ei ava LocalDB ühendust.
        Assert.False(db.Database.HasPendingModelChanges());
    }

    [Fact]
    public void HindDecimaliks_GenereeribSqlServeriHinnamuudatuse()
    {
        using var db = new AppDbContext();
        string script = db.GetService<IMigrator>().GenerateScript(
            "20261116112010_LisaGarantiiKuudes", "20261210101524_HindDecimaliks");
        Assert.Contains("ALTER COLUMN [Hind] decimal(18,2) NOT NULL", script);
        Assert.DoesNotContain("DROP TABLE [Toodetabel]", script);
    }
}
