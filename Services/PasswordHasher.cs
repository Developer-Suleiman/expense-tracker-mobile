using System.Security.Cryptography;

namespace PersonalExpenseTracker.Services
{
    /// <summary>
    /// Hashes passwords with PBKDF2 so they are never stored as plain text.
    /// Stored format: "pbkdf2$iterations$salt$hash" (salt and hash in Base64).
    /// </summary>
    public static class PasswordHasher
    {
        private const int SaltSize = 16;
        private const int HashSize = 32;
        private const int Iterations = 100_000;
        private const string Prefix = "pbkdf2";

        public static string Hash(string password)
        {
            byte[] salt = RandomNumberGenerator.GetBytes(SaltSize);
            byte[] hash = Rfc2898DeriveBytes.Pbkdf2(password, salt, Iterations, HashAlgorithmName.SHA256, HashSize);
            return $"{Prefix}${Iterations}${Convert.ToBase64String(salt)}${Convert.ToBase64String(hash)}";
        }

        public static bool IsHashed(string stored) =>
            !string.IsNullOrEmpty(stored) && stored.StartsWith(Prefix + "$");

        public static bool Verify(string password, string stored)
        {
            if (!IsHashed(stored))
            {
                return false;
            }

            string[] parts = stored.Split('$');
            if (parts.Length != 4 || !int.TryParse(parts[1], out int iterations))
            {
                return false;
            }

            byte[] salt = Convert.FromBase64String(parts[2]);
            byte[] expected = Convert.FromBase64String(parts[3]);
            byte[] actual = Rfc2898DeriveBytes.Pbkdf2(password, salt, iterations, HashAlgorithmName.SHA256, expected.Length);

            // Constant-time comparison so timing doesn't leak how much of the hash matched
            return CryptographicOperations.FixedTimeEquals(actual, expected);
        }
    }
}
