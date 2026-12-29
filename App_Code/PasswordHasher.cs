using System;
using System.Security.Cryptography;

/// <summary>
/// Hashes passwords with PBKDF2, so the database never holds the password itself.
/// The result is 50 characters long to fit the existing Password column.
/// </summary>
namespace MultiUserAddressBook
{
    public static class PasswordHasher
    {
        private const string Prefix = "1$";
        private const int HashedLength = 50;
        private const int SaltSize = 16;
        private const int KeySize = 20;
        private const int Iterations = 300000;

        public static string Hash(string password)
        {
            byte[] salt = new byte[SaltSize];
            using (RandomNumberGenerator random = RandomNumberGenerator.Create())
                random.GetBytes(salt);

            byte[] result = new byte[SaltSize + KeySize];
            Buffer.BlockCopy(salt, 0, result, 0, SaltSize);
            Buffer.BlockCopy(DeriveKey(password, salt), 0, result, SaltSize, KeySize);
            return Prefix + Convert.ToBase64String(result);
        }

        public static bool IsHashed(string stored)
        {
            return stored.Length == HashedLength && stored.StartsWith(Prefix, StringComparison.Ordinal);
        }

        // Accounts from before passwords were hashed still hold plain text until their next login.
        public static bool Verify(string password, string stored)
        {
            if (!IsHashed(stored))
                return password == stored;

            byte[] data = Convert.FromBase64String(stored.Substring(Prefix.Length));
            byte[] salt = new byte[SaltSize];
            Buffer.BlockCopy(data, 0, salt, 0, SaltSize);

            byte[] key = DeriveKey(password, salt);
            int difference = 0;
            for (int i = 0; i < KeySize; i++)
                difference |= key[i] ^ data[SaltSize + i];
            return difference == 0;
        }

        private static byte[] DeriveKey(string password, byte[] salt)
        {
            using (Rfc2898DeriveBytes derive = new Rfc2898DeriveBytes(password, salt, Iterations))
                return derive.GetBytes(KeySize);
        }
    }
}
