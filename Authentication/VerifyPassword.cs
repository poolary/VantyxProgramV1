using Konscious.Security.Cryptography;
using System.Security.Cryptography;
using System.Text;

namespace ECommerce.Authentication
{
    public class Verify()
    {
        public static bool VerifyPassword(string password, string hashedPassword)
        {
            var parts = hashedPassword.Split('$');
            if (parts.Length < 6) return false;

            var config = parts[3].Split(',');
            int memory = int.Parse(config[0].Split('=')[1]);
            int parallelism = int.Parse(config[1].Split('=')[1]);
            int itearions = int.Parse(config[2].Split('=')[1]);

            byte[] salt = Convert.FromBase64String(parts[4]);
            byte[] originalHash = Convert.FromBase64String(parts[5]);

            using var argon2 = new Argon2id(Encoding.UTF8.GetBytes(password))
            {
                Iterations = itearions,
                MemorySize = memory,
                Salt = salt,
                DegreeOfParallelism = parallelism
            };

            byte[] newHash = argon2.GetBytes(originalHash.Length);

            return CryptographicOperations.FixedTimeEquals(originalHash, newHash);
        }
    }
}