using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Security.Cryptography;

namespace Wordsearch
{
    internal static class Program
    {
        /// <summary>
        /// The main entry point for the application.
        /// </summary>
        [STAThread]
        static void Main()
        {
            Application.EnableVisualStyles();
            Application.SetCompatibleTextRenderingDefault(false);
            Login login = new Login();
            login.Show();
            Application.Run();
        }

        public static string GenerateShortUuid()
        {
            // Define the length of the generated hex string
            int length = 8;

            // Define the characters that can be used in the random string
            string characters = "0123456789abcdef";

            // Initialize a StringBuilder to store the result
            StringBuilder result = new StringBuilder();

            // Initialize a random number generator
            Random random = new Random();

            // Loop n times to generate an n-character string
            for (int i = 0; i < length; i++)
            {
                // Generate a random index to pick a character from the set
                int randomIndex = random.Next(characters.Length);

                // Append the randomly selected character to the result string
                result.Append(characters[randomIndex]);
            }

            // Return the final 8-character random string
            return result.ToString();
        }
        public static string GenerateSaltAsString()
        {
            // Generate a random salt
            byte[] salt = GenerateSalt();

            // Convert the byte array to a Base64-encoded string
            string saltAsString = Convert.ToBase64String(salt);

            return saltAsString;
        }

        private static byte[] GenerateSalt()
        {
            // Create a secure random number generator
            using (System.Security.Cryptography.RNGCryptoServiceProvider rng = new System.Security.Cryptography.RNGCryptoServiceProvider())
            {
                byte[] salt = new byte[32]; // 32 bytes or more for a good salt
                rng.GetBytes(salt);
                return salt;
            }
        }
        public static string HashPassword(string password, string salt)
        {
            // Convert the salt from string to byte array
            byte[] saltBytes = Convert.FromBase64String(salt);

            // Iterations should be chosen based on the hardware and computational resources available
            int iterations = 10000; // You can adjust this value based on your requirements

            using (Rfc2898DeriveBytes pbkdf2 = new Rfc2898DeriveBytes(password, saltBytes, iterations))
            {
                byte[] hash = pbkdf2.GetBytes(32); // 32 bytes for a 256-bit key

                // Combine the salt and hash and convert to Base64 for storage
                byte[] hashWithSalt = new byte[saltBytes.Length + hash.Length];
                Array.Copy(saltBytes, 0, hashWithSalt, 0, saltBytes.Length);
                Array.Copy(hash, 0, hashWithSalt, saltBytes.Length, hash.Length);

                return Convert.ToBase64String(hashWithSalt);
            }
        }
    }
}

