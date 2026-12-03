# Autod ja Omanikud

Autoteeninduse WinFormsi halduspaneel omanike, autode, teenuste ja hooldusajaloo jaoks.

## Käivitamine Visual Studios

1. Kasuta Windowsis Visual Studiot, mis toetab .NET 10 SDK-d. Paigalda **.NET desktop development** ja **SQL Server Express LocalDB**.
2. Ava `AutodJaOmanikud.slnx` hoidla juurkaustas ja määra käivitusprojektiks `AutodJaOmanikud`.
3. Käivita F5-ga. EF Core rakendab migratsioonid käivitamisel ja loob LocalDB andmebaasi `AutodJaOmanikud` kasutaja vaikimisi instantsis `(localdb)\MSSQLLocalDB`.

Package Manager Console'is saab sama migratsiooni käsitsi rakendada:

```powershell
Update-Database -Project AutodJaOmanikud.Data -StartupProject AutodJaOmanikud.Data
```

`InitialExtendedSchema` on juba projektis. Mudeli muutmisel loo uus migratsioon:

```powershell
Add-Migration MigratsiooniNimi -Project AutodJaOmanikud.Data -StartupProject AutodJaOmanikud.Data -OutputDir Data/Migrations
Update-Database -Project AutodJaOmanikud.Data -StartupProject AutodJaOmanikud.Data
```

Andmebaasi skeemi uuendab `Update-Database`. Kirjete lisamisel, muutmisel ja kustutamisel kutsub rakendus EF Core'i `SaveChanges()` ning laadib tabelid uuesti.

## Registrid

- **Omanikud** ja **Autod** võimaldavad kirjeid lisada, muuta ja kustutada. Auto lisamisel tuleb valida omanik. Registreerimisnumber on unikaalne.
- **Hooldus ja Teenused** kuvab teenuste hinnakirja ja hooldusajaloo. Hoolduskirje liitvõti koosneb autost, teenusest ja kuupäevast. Sama teenust saab samale autole registreerida eri kuupäevadel.
- Omaniku või auto kustutamisel kinnita seotud hooldusajaloo kustutamine. Kasutusel oleva teenuse saab kustutada pärast selle hoolduskirjete eemaldamist või muutmist.

## Kontroll

WinFormsi projekt ehitatakse ka Linuxis, kuid LocalDB ja kasutajaliides töötavad Windowsis.

```sh
dotnet build AutodJaOmanikud.slnx
dotnet run --project Tests/Autod.StorageChecks
```

Andmekihi kontroll kasutab mälus töötavat SQLite'i ja kontrollib CRUD-i, seoseid, liitvõtme muutmist ning kustutamise reegleid.
