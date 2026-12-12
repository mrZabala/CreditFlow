using System;
using System.Security.Cryptography;

namespace CreditFlow.Common.Helpers
{
    public static class PasswordHasher
    {
        private const int SaltSize = 16;
        private const int KeySize = 32;
        private const int Iterations = 100000;

        public static string Hash(string password)
        {
            if (string.IsNullOrWhiteSpace(password)) throw new ArgumentException("La contraseña es obligatoria.", nameof(password));
            var salt = new byte[SaltSize];
            using (var random = RandomNumberGenerator.Create()) random.GetBytes(salt);
            using (var deriveBytes = new Rfc2898DeriveBytes(password, salt, Iterations, HashAlgorithmName.SHA256))
            {
                var key = deriveBytes.GetBytes(KeySize);
                return string.Format("{0}.{1}.{2}", Iterations, Convert.ToBase64String(salt), Convert.ToBase64String(key));
            }
        }

        public static bool Verify(string password, string encodedHash)
        {
            if (string.IsNullOrWhiteSpace(password) || string.IsNullOrWhiteSpace(encodedHash)) return false;
            var parts = encodedHash.Split('.');
            if (parts.Length != 3 || !int.TryParse(parts[0], out var iterations)) return false;
            try
            {
                var salt = Convert.FromBase64String(parts[1]);
                var expected = Convert.FromBase64String(parts[2]);
                using (var deriveBytes = new Rfc2898DeriveBytes(password, salt, iterations, HashAlgorithmName.SHA256))
                {
                    var actual = deriveBytes.GetBytes(expected.Length);
                    return CryptographicOperations.FixedTimeEquals(actual, expected);
                }
            }
            catch (FormatException) { return false; }
        }
    }
}
