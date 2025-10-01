using System.Security.Cryptography;

namespace Telemedicine.Core.Helper
{
    public class PasswordHasher
    {
        // Хэширование пароля
        public static string HashPassword(string password)
        {
            byte[] saltBytes = RandomNumberGenerator.GetBytes(16);

            using var pbkdf2 = new Rfc2898DeriveBytes(
                password,
                saltBytes,
                100000,
                HashAlgorithmName.SHA256);

            byte[] hashBytes = pbkdf2.GetBytes(32);

            string hash = Convert.ToBase64String(hashBytes);
            string salt = Convert.ToBase64String(saltBytes);

            // Возвращаем в виде "hash:salt"
            return $"{hash}:{salt}";
        }


        // Проверка пароля
        public static bool VerifyPassword(string password, string storedHashSalt)
        {
            var parts = storedHashSalt.Split(':');
            if (parts.Length != 2)
                return false;

            string storedHash = parts[0];
            string storedSalt = parts[1];

            byte[] saltBytes = Convert.FromBase64String(storedSalt);

            using var pbkdf2 = new Rfc2898DeriveBytes(
                password,
                saltBytes,
                100000,
                HashAlgorithmName.SHA256);

            byte[] hashBytes = pbkdf2.GetBytes(32);
            string computedHash = Convert.ToBase64String(hashBytes);

            return computedHash == storedHash;
        }

    }
}
