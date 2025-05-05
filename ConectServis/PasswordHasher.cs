using System.Security.Cryptography;
using System.Text;

namespace TireWarehouse.ConectServis
{
    public static class PasswordHasher
    {
        /// <summary>
        /// Hashes the password using SHA256.
        /// </summary>
        /// <param name="password">The plain text password.</param>
        /// <returns>Hexadecimal string of SHA256 hash.</returns>
        public static string HashPassword(string password)
        {
            if (string.IsNullOrEmpty(password))
                throw new ArgumentException("Password cannot be null or empty.", nameof(password));

            using SHA256 sha256 = SHA256.Create();
            byte[] passwordBytes = Encoding.UTF8.GetBytes(password);
            byte[] hashBytes = sha256.ComputeHash(passwordBytes);

            StringBuilder sb = new();
            foreach (byte b in hashBytes)
                sb.Append(b.ToString("x2")); // Convert each byte to hex

            return sb.ToString();
        }

        /// <summary>
        /// Verifies that the entered password matches the stored SHA256 hash.
        /// </summary>
        /// <param name="enteredPassword">Password entered by the user.</param>
        /// <param name="storedHash">Hash stored in the database.</param>
        /// <returns>True if passwords match, false otherwise.</returns>
        public static bool VerifyPassword(string enteredPassword, string storedHash)
        {
            if (string.IsNullOrWhiteSpace(enteredPassword) || string.IsNullOrWhiteSpace(storedHash))
                return false;

            string enteredHash = HashPassword(enteredPassword);
            return string.Equals(enteredHash, storedHash, StringComparison.OrdinalIgnoreCase);
        }
    }
}

