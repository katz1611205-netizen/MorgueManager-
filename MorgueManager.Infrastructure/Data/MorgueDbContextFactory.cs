using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Design;

namespace MorgueManager.Infrastructure.Data
{
    /// <summary>
    /// Factory để tạo DbContext trong design-time (khi chạy migration)
    /// </summary>
    public class MorgueDbContextFactory : IDesignTimeDbContextFactory<MorgueDbContext>
    {
        public MorgueDbContext CreateDbContext(string[] args)
        {
            var optionsBuilder = new DbContextOptionsBuilder<MorgueDbContext>();
            
            // Connection string cho design-time
            // Sử dụng connection string từ appsettings.json của WebAPI
            optionsBuilder.UseSqlServer(
                "Server=DESKTOP-BCN2FPS;Database=MorgueDB;Trusted_Connection=True;TrustServerCertificate=True;Connection Timeout=30;Command Timeout=60;Pooling=true;Max Pool Size=100;Min Pool Size=5;",
                b => b.MigrationsAssembly("MorgueManager.Infrastructure")
            );

            return new MorgueDbContext(optionsBuilder.Options);
        }
    }
}
