using Microsoft.EntityFrameworkCore;
using MorgueManager.Infrastructure.Data;
using System;
using System.Linq;
using System.Security.Cryptography;
using System.Text;
using System.Threading.Tasks;

namespace MorgueManager.Infrastructure.Utilities
{
    /// <summary>
    /// Console app để debug và fix vấn đề đăng nhập
    /// </summary>
    public class LoginDebugger
    {
        private readonly MorgueDbContext _context;

        public LoginDebugger(MorgueDbContext context)
        {
            _context = context;
        }

        /// <summary>
        /// Kiểm tra và in thông tin user admin
        /// </summary>
        public async Task CheckAdminUserAsync()
        {
            Console.WriteLine("=== CHECKING ADMIN USER ===\n");

            var admin = await _context.Users
                .IgnoreQueryFilters() // Bỏ qua soft delete filter
                .FirstOrDefaultAsync(u => u.Username == "admin");

            if (admin == null)
            {
                Console.WriteLine("❌ KHÔNG TÌM THẤY USER ADMIN!");
                Console.WriteLine("Vui lòng chạy migration để tạo user admin.");
                return;
            }

            Console.WriteLine($"✅ User tìm thấy:");
            Console.WriteLine($"   ID:           {admin.Id}");
            Console.WriteLine($"   Username:     {admin.Username}");
            Console.WriteLine($"   FullName:     {admin.FullName}");
            Console.WriteLine($"   IsActive:     {admin.IsActive}");
            Console.WriteLine($"   IsDeleted:    {admin.IsDeleted}");
            Console.WriteLine($"   PasswordHash: {admin.PasswordHash}");
            Console.WriteLine();

            // Test các mật khẩu phổ biến
            var testPasswords = new[] { "admin123", "Admin123", "Admin@123", "admin@123" };
            
            Console.WriteLine("=== TESTING PASSWORDS ===\n");
            foreach (var pwd in testPasswords)
            {
                string hash = ComputeSHA256Hash(pwd);
                bool match = string.Equals(admin.PasswordHash, hash, StringComparison.OrdinalIgnoreCase);
                
                Console.WriteLine($"Password: '{pwd}'");
                Console.WriteLine($"Hash:     {hash}");
                Console.WriteLine($"Match:    {(match ? "✅ YES" : "❌ NO")}");
                Console.WriteLine();
            }
        }

        /// <summary>
        /// Fix mật khẩu admin thành "admin123"
        /// </summary>
        public async Task<bool> FixAdminPasswordAsync()
        {
            Console.WriteLine("=== FIXING ADMIN PASSWORD ===\n");

            var admin = await _context.Users
                .IgnoreQueryFilters()
                .FirstOrDefaultAsync(u => u.Username == "admin");

            if (admin == null)
            {
                Console.WriteLine("❌ Không tìm thấy user admin!");
                return false;
            }

            string newPassword = "admin123";
            string newHash = ComputeSHA256Hash(newPassword);

            Console.WriteLine($"Old Hash: {admin.PasswordHash}");
            Console.WriteLine($"New Hash: {newHash}");
            Console.WriteLine($"Password: {newPassword}");

            admin.PasswordHash = newHash;
            admin.IsActive = true;
            admin.IsDeleted = false;

            await _context.SaveChangesAsync();

            Console.WriteLine("\n✅ Password updated successfully!");
            Console.WriteLine($"   Username: admin");
            Console.WriteLine($"   Password: {newPassword}");
            
            return true;
        }

        /// <summary>
        /// Test login với username và password
        /// </summary>
        public async Task<bool> TestLoginAsync(string username, string password)
        {
            Console.WriteLine($"\n=== TESTING LOGIN ===");
            Console.WriteLine($"Username: {username}");
            Console.WriteLine($"Password: {password}\n");

            var user = await _context.Users
                .FirstOrDefaultAsync(u => u.Username == username);

            if (user == null)
            {
                Console.WriteLine("❌ User không tồn tại.");
                return false;
            }

            if (!user.IsActive)
            {
                Console.WriteLine("❌ Tài khoản đã bị khóa.");
                return false;
            }

            string inputHash = ComputeSHA256Hash(password);
            bool isHashMatch = string.Equals(user.PasswordHash, inputHash, StringComparison.OrdinalIgnoreCase);
            bool isPlainTextMatch = (user.PasswordHash == password);

            Console.WriteLine($"Input Hash:       {inputHash}");
            Console.WriteLine($"Stored Hash:      {user.PasswordHash}");
            Console.WriteLine($"Hash Match:       {(isHashMatch ? "✅ YES" : "❌ NO")}");
            Console.WriteLine($"Plain Text Match: {(isPlainTextMatch ? "✅ YES" : "❌ NO")}");

            if (isHashMatch || isPlainTextMatch)
            {
                Console.WriteLine("\n✅ ĐĂNG NHẬP THÀNH CÔNG!");
                return true;
            }
            else
            {
                Console.WriteLine("\n❌ ĐĂNG NHẬP THẤT BẠI!");
                return false;
            }
        }

        private string ComputeSHA256Hash(string input)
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
        /// Menu interactive
        /// </summary>
        public async Task RunInteractiveAsync()
        {
            while (true)
            {
                Console.Clear();
                Console.WriteLine("═══════════════════════════════════════");
                Console.WriteLine("   LOGIN DEBUGGER - MORGUE MANAGER");
                Console.WriteLine("═══════════════════════════════════════\n");
                Console.WriteLine("1. Kiểm tra thông tin admin");
                Console.WriteLine("2. Fix mật khẩu admin thành 'admin123'");
                Console.WriteLine("3. Test login");
                Console.WriteLine("4. Thoát");
                Console.WriteLine();
                Console.Write("Chọn chức năng (1-4): ");

                string? choice = Console.ReadLine();

                switch (choice)
                {
                    case "1":
                        Console.Clear();
                        await CheckAdminUserAsync();
                        break;
                    case "2":
                        Console.Clear();
                        await FixAdminPasswordAsync();
                        break;
                    case "3":
                        Console.Clear();
                        Console.Write("Username: ");
                        string? username = Console.ReadLine();
                        Console.Write("Password: ");
                        string? password = Console.ReadLine();
                        if (!string.IsNullOrEmpty(username) && !string.IsNullOrEmpty(password))
                        {
                            await TestLoginAsync(username, password);
                        }
                        break;
                    case "4":
                        return;
                    default:
                        Console.WriteLine("\n❌ Lựa chọn không hợp lệ!");
                        break;
                }

                Console.WriteLine("\nPress any key to continue...");
                Console.ReadKey();
            }
        }
    }
}
