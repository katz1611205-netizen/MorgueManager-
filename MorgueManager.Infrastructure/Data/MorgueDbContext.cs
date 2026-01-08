using Microsoft.EntityFrameworkCore;
using MorgueManager.Core.Entities;
using MorgueManager.Core.Enums;
using MorgueManager.Infrastructure.Configurations;
using System.Reflection.Emit;

namespace MorgueManager.Infrastructure.Data
{
    public class MorgueDbContext : DbContext
    {
        public MorgueDbContext(DbContextOptions<MorgueDbContext> options) : base(options)
        {
        }

        public DbSet<AppUser> Users { get; set; }
        public DbSet<Storage> Storages { get; set; }
        public DbSet<Corpse> Corpses { get; set; }
        public DbSet<PersonalBelonging> PersonalBelongings { get; set; }
        public DbSet<MaintenanceLog> MaintenanceLogs { get; set; }
        public DbSet<SystemConfig> SystemConfigs { get; set; }

        // --- THÊM DBSET PHÁP Y ---
        public DbSet<AutopsyRecord> AutopsyRecords { get; set; }
        public DbSet<ActivityLog> ActivityLogs { get; set; }
        
        // --- THÊM DBSET CA TRỰC ---
        public DbSet<Shift> Shifts { get; set; }
        public DbSet<Schedule> Schedules { get; set; }
        public DbSet<ShiftActivity> ShiftActivities { get; set; }
        public DbSet<ShiftTemplate> ShiftTemplates { get; set; }
        
        // Phase 3: Report Features
        public DbSet<ReportTemplate> ReportTemplates { get; set; }
        public DbSet<ScheduledReport> ScheduledReports { get; set; }
        public DbSet<ReportHistory> ReportHistories { get; set; }

        // Phase 7: Security & Audit
        public DbSet<ReportAuditLog> ReportAuditLogs { get; set; }

        // --- THÊM DBSET TOUR ---
        public DbSet<UserTourProgress> UserTourProgresses { get; set; }

        // --- THÊM DBSET OTP ---
        public DbSet<OtpToken> OtpTokens { get; set; }
        public DbSet<BlockedIp> BlockedIps { get; set; }
        public DbSet<OtpAnalytics> OtpAnalytics { get; set; }
        public DbSet<TrustedDevice> TrustedDevices { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            // Cấu hình Global Query Filter cho Soft Delete (IsDeleted)
            modelBuilder.Entity<AppUser>().HasQueryFilter(x => !x.IsDeleted);
            modelBuilder.Entity<Storage>().HasQueryFilter(x => !x.IsDeleted);
            modelBuilder.Entity<Corpse>().HasQueryFilter(x => !x.IsDeleted);
            modelBuilder.Entity<PersonalBelonging>().HasQueryFilter(x => !x.IsDeleted);
            modelBuilder.Entity<MaintenanceLog>().HasQueryFilter(x => !x.IsDeleted);
            modelBuilder.Entity<SystemConfig>().HasQueryFilter(x => !x.IsDeleted);
            modelBuilder.Entity<AutopsyRecord>().HasQueryFilter(x => !x.IsDeleted);
            modelBuilder.Entity<ActivityLog>().HasQueryFilter(x => !x.IsDeleted);
            modelBuilder.Entity<UserTourProgress>().HasQueryFilter(x => !x.IsDeleted);
            modelBuilder.Entity<OtpToken>().HasQueryFilter(x => !x.IsDeleted);
            modelBuilder.Entity<BlockedIp>().HasQueryFilter(x => !x.IsDeleted);
            modelBuilder.Entity<TrustedDevice>().HasQueryFilter(x => !x.IsDeleted);

            // 2. Cấu hình Unique Index & Constraints
            modelBuilder.Entity<Storage>().HasIndex(s => s.LocationCode).IsUnique();
            modelBuilder.Entity<AppUser>().HasIndex(u => u.Username).IsUnique();
            modelBuilder.Entity<Corpse>().HasIndex(c => c.IdentityNumber).IsUnique();
            modelBuilder.Entity<UserTourProgress>().HasIndex(x => new { x.UserId, x.ModuleName }).IsUnique();
            
            // OTP Token Indexes
            modelBuilder.Entity<OtpToken>().HasIndex(x => new { x.Email, x.Purpose, x.IsUsed });
            modelBuilder.Entity<OtpToken>().HasIndex(x => x.ExpiresAt);
            
            // Blocked IP Indexes
            modelBuilder.Entity<BlockedIp>().HasIndex(x => x.IpAddress);
            modelBuilder.Entity<BlockedIp>().HasIndex(x => x.BlockedUntil);
            
            // OTP Analytics Indexes
            modelBuilder.Entity<OtpAnalytics>().HasIndex(x => new { x.Date, x.Purpose });
            
            // Trusted Device Indexes
            modelBuilder.Entity<TrustedDevice>().HasIndex(x => new { x.Email, x.DeviceFingerprint }).IsUnique();
            modelBuilder.Entity<TrustedDevice>().HasIndex(x => x.ExpiresAt);

            // ✅ FIX EF Core Warnings: Configure FK relationships with matching query filters
            modelBuilder.Entity<ReportHistory>()
                .HasOne(r => r.CreatedByUser)
                .WithMany()
                .HasForeignKey(r => r.CreatedByUserId)
                .OnDelete(DeleteBehavior.Restrict)
                .IsRequired(false); // Make optional to avoid warning

            modelBuilder.Entity<ReportTemplate>()
                .HasOne(r => r.CreatedByUser)
                .WithMany()
                .HasForeignKey(r => r.CreatedByUserId)
                .OnDelete(DeleteBehavior.Restrict)
                .IsRequired(false);

            modelBuilder.Entity<Schedule>()
                .HasOne<AppUser>()
                .WithMany()
                .HasForeignKey(s => s.UserId)
                .OnDelete(DeleteBehavior.Restrict)
                .IsRequired(false);

            modelBuilder.Entity<ScheduledReport>()
                .HasOne(sr => sr.CreatedByUser)
                .WithMany()
                .HasForeignKey(sr => sr.CreatedByUserId)
                .OnDelete(DeleteBehavior.Restrict)
                .IsRequired(false);
            
            // 3. Áp dụng Shift Configurations
            modelBuilder.ApplyConfiguration(new ShiftConfiguration());
            modelBuilder.ApplyConfiguration(new ScheduleConfiguration());
            modelBuilder.ApplyConfiguration(new ShiftActivityConfiguration());

            // 4. OTP Configuration
            modelBuilder.ApplyConfiguration(new OtpTokenConfiguration());

            // 5. Phase 9: Performance Indexes
            modelBuilder.ApplyConfiguration(new PerformanceIndexConfiguration());
            modelBuilder.ApplyConfiguration(new StoragePerformanceIndexConfiguration());
            modelBuilder.ApplyConfiguration(new MaintenanceLogPerformanceIndexConfiguration());

            // 6. Data Seeding
            SeedData(modelBuilder);
        }

        private void SeedData(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<AppUser>().HasData(new AppUser
            {
                Id = 1,
                Username = "admin",
                PasswordHash = "240BE518FABD2724DDB6F04EEB1DA5967448D7E831C08C8FA822809F74C720A9",
                FullName = "Admin",
                Role = UserRole.Admin,
                IsActive = true,
                CreatedDate = DateTime.Now
            });

            modelBuilder.Entity<SystemConfig>().HasData(
                new SystemConfig { Id = 1, Key = "PricePerDay", Value = "500000", Description = "Giá lưu kho mỗi ngày (VND)" },
                new SystemConfig { Id = 2, Key = "WarningThreshold", Value = "30", Description = "Cảnh báo lưu lâu quá (ngày)" }
            );

            var storages = new List<Storage>();
            int idCounter = 1;

            for (int i = 1; i <= 10; i++)
            {
                storages.Add(new Storage { Id = idCounter++, LocationCode = $"A-{i:00}", Zone = StorageZone.A, State = StorageState.Available, CreatedDate = DateTime.Now });
            }

            for (int i = 1; i <= 10; i++)
            {
                storages.Add(new Storage { Id = idCounter++, LocationCode = $"B-{i:00}", Zone = StorageZone.B, State = StorageState.Available, CreatedDate = DateTime.Now });
            }

            modelBuilder.Entity<Storage>().HasData(storages);
        }
    }
}
