namespace Tooded_2;

public class KasutajaTeenus
{
    private readonly AppDbContext db;

    // Saame andmebaasikonteksti väljastpoolt
    public KasutajaTeenus(AppDbContext db)
    {
        this.db = db;
    }

    public Kasutaja? LogiSisse(string kasutajanimi, string parool)
    {
        // Eemaldame kasutajanime ümbert tühikud
        string nimi = kasutajanimi.Trim();

        // Otsime kasutajat andmebaasist
        var kasutaja = db.Kasutajatabel
            .FirstOrDefault(k => k.Kasutajanimi == nimi);

        // Puuduv kasutaja või vale parool tähendab ebaõnnestunud sisselogimist
        if (kasutaja == null ||
            !Parool.Kontrolli(parool, kasutaja.ParoolHash))
        {
            return null;
        }

        // Tagastame tuvastatud kasutaja
        return kasutaja;
    }
}