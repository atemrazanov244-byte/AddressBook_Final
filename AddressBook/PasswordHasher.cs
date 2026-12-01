using System.Security.Cryptography;

namespace AddressBook;

/// <summary>Хеширование паролей: PBKDF2-SHA256 + случайная соль. Пароли в БД в открытом виде не хранятся.</summary>
public static class PasswordHasher
{
    private const int Iterations = 100_000;

    public static string NewSalt() => Convert.ToBase64String(RandomNumberGenerator.GetBytes(16));

    public static string Hash(string password, string saltBase64)
    {
        byte[] salt = Convert.FromBase64String(saltBase64);
        byte[] hash = Rfc2898DeriveBytes.Pbkdf2(password, salt, Iterations, HashAlgorithmName.SHA256, 32);
        return Convert.ToBase64String(hash);
    }

    public static bool Verify(string password, string saltBase64, string expectedHash)
    {
        byte[] actual = Convert.FromBase64String(Hash(password, saltBase64));
        byte[] expected = Convert.FromBase64String(expectedHash);
        return CryptographicOperations.FixedTimeEquals(actual, expected);
    }
}
