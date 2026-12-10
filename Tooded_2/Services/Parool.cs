using System.Security.Cryptography;

namespace Tooded_2;
// Parooli hashimine ja kontrollimine (parooli ei hoita selgelt andmebaasis)
public static class Parool
{
    // Loob hashi kujul "sool:hash" (mõlemad Base64)
    public static string Hashi(string parool)
    {
        byte[] sool = RandomNumberGenerator.GetBytes(16);
        byte[] hash = Rfc2898DeriveBytes.Pbkdf2(parool, sool, 100_000, HashAlgorithmName.SHA256, 32);
        return Convert.ToBase64String(sool) + ":" + Convert.ToBase64String(hash);
    }

    // Kontrollib sisestatud parooli salvestatud hashi vastu
    public static bool Kontrolli(string parool, string salvestatud)
    {
        var osad = salvestatud.Split(':');
        if (osad.Length != 2)
            return false;
        Span<byte> sool = stackalloc byte[16];
        Span<byte> oodatud = stackalloc byte[32];
        if (!Convert.TryFromBase64String(osad[0], sool, out int soolaPikkus) || soolaPikkus != sool.Length ||
            !Convert.TryFromBase64String(osad[1], oodatud, out int rasiPikkus) || rasiPikkus != oodatud.Length)
            return false;
        byte[] hash = Rfc2898DeriveBytes.Pbkdf2(parool, sool, 100_000, HashAlgorithmName.SHA256, 32);
        return CryptographicOperations.FixedTimeEquals(hash, oodatud);
    }
}
