using System.Security.Cryptography;
using System.Text;

namespace RestaurantPOS.BLL.Helpers
{
    /// <summary>
    /// Simple, dependency-free password hasher using PBKDF2 with random salt.
    /// Storage format: {iterations}.{base64-salt}.{base64-hash}
    /// </summary>
    public static class PasswordHasher
    {
        private const int SaltSize = 16;       // 128 bit
        private const int KeySize = 32;        // 256 bit
        private const int Iterations = 100_000;
        private static readonly HashAlgorithmName Algo = HashAlgorithmName.SHA256;

        public static string Hash(string password)
        {
            if (string.IsNullOrEmpty(password))
                throw new ArgumentException("Password cannot be empty.", nameof(password));

            byte[] salt = RandomNumberGenerator.GetBytes(SaltSize);
            byte[] hash = Rfc2898DeriveBytes.Pbkdf2(
                Encoding.UTF8.GetBytes(password), salt, Iterations, Algo, KeySize);

            return $"{Iterations}.{Convert.ToBase64String(salt)}.{Convert.ToBase64String(hash)}";
        }

        public static bool Verify(string password, string stored)
        {
            if (string.IsNullOrWhiteSpace(stored)) return false;
            var parts = stored.Split('.', 3);
            if (parts.Length != 3) return false;

            if (!int.TryParse(parts[0], out int iterations)) return false;

            byte[] salt = Convert.FromBase64String(parts[1]);
            byte[] expected = Convert.FromBase64String(parts[2]);

            byte[] actual = Rfc2898DeriveBytes.Pbkdf2(
                Encoding.UTF8.GetBytes(password), salt, iterations, Algo, expected.Length);

            return CryptographicOperations.FixedTimeEquals(actual, expected);
        }
    }
}
