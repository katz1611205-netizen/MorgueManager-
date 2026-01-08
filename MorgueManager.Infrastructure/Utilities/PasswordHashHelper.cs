using System;
using System.Security.Cryptography;
using System.Text;

namespace MorgueManager.Infrastructure.Utilities
{
    /// <summary>
    /// Tiện ích để test và kiểm tra password hash
    /// </summary>
    public static class PasswordHashHelper
    {
        /// <summary>
        /// Tính SHA256 hash của một string
        /// </summary>
        public static string ComputeSHA256Hash(string input)
        {
            if (string.IsNullOrEmpty(input)) return string.Empty;

            using (var sha256 = SHA256.Create())
            {
                var bytes = Encoding.UTF8.GetBytes(input);
                var hash = sha256.ComputeHash(bytes);
                return Convert.ToHexString(hash);
            }
        }

        /// <summary>
        /// So sánh password với hash (case-insensitive)
        /// </summary>
        public static bool VerifyPassword(string password, string storedHash)
        {
            if (string.IsNullOrEmpty(password) || string.IsNullOrEmpty(storedHash))
                return false;

            string computedHash = ComputeSHA256Hash(password);
            return string.Equals(storedHash, computedHash, StringComparison.OrdinalIgnoreCase);
        }

        /// <summary>
        /// Test và in ra console các hash phổ biến
        /// </summary>
        public static void PrintCommonPasswordHashes()
        {
            var passwords = new[] { "admin123", "Admin123", "Admin@123", "admin@123" };
            
            Console.WriteLine("=== COMMON PASSWORD HASHES ===");
            foreach (var pwd in passwords)
            {
                string hash = ComputeSHA256Hash(pwd);
                Console.WriteLine($"Password: '{pwd}'");
                Console.WriteLine($"Hash:     {hash}");
                Console.WriteLine();
            }
        }

        /// <summary>
        /// Main method để chạy standalone test
        /// </summary>
        public static void Main(string[] args)
        {
            Console.WriteLine("Password Hash Utility Tool");
            Console.WriteLine("==========================\n");

            if (args.Length > 0)
            {
                // Nếu có argument, hash nó
                string password = string.Join(" ", args);
                Console.WriteLine($"Input: {password}");
                Console.WriteLine($"SHA256 Hash: {ComputeSHA256Hash(password)}");
            }
            else
            {
                // Không có argument, in ra các hash phổ biến
                PrintCommonPasswordHashes();

                // Interactive mode
                Console.WriteLine("\n=== INTERACTIVE MODE ===");
                Console.WriteLine("Enter password to hash (or 'exit' to quit):");
                
                while (true)
                {
                    Console.Write("> ");
                    string? input = Console.ReadLine();
                    
                    if (string.IsNullOrEmpty(input) || input.ToLower() == "exit")
                        break;

                    string hash = ComputeSHA256Hash(input);
                    Console.WriteLine($"Hash: {hash}\n");
                }
            }

            Console.WriteLine("\nPress any key to exit...");
            Console.ReadKey();
        }
    }
}
