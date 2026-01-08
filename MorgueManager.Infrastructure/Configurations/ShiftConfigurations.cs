using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using MorgueManager.Core.Entities;

namespace MorgueManager.Infrastructure.Configurations
{
    public class ShiftConfiguration : IEntityTypeConfiguration<Shift>
    {
        public void Configure(EntityTypeBuilder<Shift> builder)
        {
            builder.ToTable("Shifts");
            
            builder.HasKey(s => s.ShiftId);
            
            builder.Property(s => s.ShiftName)
                .IsRequired()
                .HasMaxLength(50);
            
            builder.Property(s => s.ColorCode)
                .HasMaxLength(20);
            
            builder.Property(s => s.Icon)
                .HasMaxLength(10);
            
            // Seed default shifts
            builder.HasData(
                new Shift
                {
                    ShiftId = 1,
                    ShiftName = "Ca Sáng",
                    StartTime = new TimeSpan(6, 0, 0),
                    EndTime = new TimeSpan(12, 0, 0),
                    DurationHours = 6,
                    ColorCode = "#10B981", // Green
                    Icon = "🌅",
                    IsActive = true,
                    DisplayOrder = 1,
                    CreatedDate = DateTime.Now
                },
                new Shift
                {
                    ShiftId = 2,
                    ShiftName = "Ca Chiều",
                    StartTime = new TimeSpan(12, 0, 0),
                    EndTime = new TimeSpan(18, 0, 0),
                    DurationHours = 6,
                    ColorCode = "#F59E0B", // Orange
                    Icon = "🌤️",
                    IsActive = true,
                    DisplayOrder = 2,
                    CreatedDate = DateTime.Now
                },
                new Shift
                {
                    ShiftId = 3,
                    ShiftName = "Ca Đêm",
                    StartTime = new TimeSpan(18, 0, 0),
                    EndTime = new TimeSpan(0, 0, 0),
                    DurationHours = 6,
                    ColorCode = "#6366F1", // Indigo
                    Icon = "🌙",
                    IsActive = true,
                    DisplayOrder = 3,
                    CreatedDate = DateTime.Now
                }
            );
        }
    }
    
    public class ScheduleConfiguration : IEntityTypeConfiguration<Schedule>
    {
        public void Configure(EntityTypeBuilder<Schedule> builder)
        {
            builder.ToTable("Schedules");
            
            builder.HasKey(s => s.ScheduleId);
            
            builder.Property(s => s.Status)
                .IsRequired();
            
            builder.Property(s => s.SubstituteReason)
                .HasMaxLength(500);
            
            builder.Property(s => s.Notes)
                .HasMaxLength(1000);
            
            // Relationships
            builder.HasOne(s => s.User)
                .WithMany()
                .HasForeignKey(s => s.UserId)
                .OnDelete(DeleteBehavior.Restrict);
            
            builder.HasOne(s => s.SubstituteUser)
                .WithMany()
                .HasForeignKey(s => s.SubstituteUserId)
                .OnDelete(DeleteBehavior.Restrict);
            
            builder.HasOne(s => s.Shift)
                .WithMany(sh => sh.Schedules)
                .HasForeignKey(s => s.ShiftId)
                .OnDelete(DeleteBehavior.Restrict);
            
            // Indexes
            builder.HasIndex(s => new { s.UserId, s.Date, s.ShiftId })
                .HasDatabaseName("IX_Schedule_User_Date_Shift");
            
            builder.HasIndex(s => s.Date)
                .HasDatabaseName("IX_Schedule_Date");
        }
    }
    
    public class ShiftActivityConfiguration : IEntityTypeConfiguration<ShiftActivity>
    {
        public void Configure(EntityTypeBuilder<ShiftActivity> builder)
        {
            builder.ToTable("ShiftActivities");
            
            builder.HasKey(a => a.ActivityId);
            
            builder.Property(a => a.Details)
                .IsRequired()
                .HasMaxLength(500);
            
            builder.Property(a => a.Notes)
                .HasMaxLength(1000);
            
            builder.Property(a => a.LocationCode)
                .HasMaxLength(20);
            
            // Relationships
            builder.HasOne(a => a.Schedule)
                .WithMany(s => s.ShiftActivities)
                .HasForeignKey(a => a.ScheduleId)
                .OnDelete(DeleteBehavior.Cascade);
            
            builder.HasOne(a => a.Corpse)
                .WithMany()
                .HasForeignKey(a => a.CorpseId)
                .OnDelete(DeleteBehavior.SetNull);
            
            // Indexes
            builder.HasIndex(a => a.ScheduleId)
                .HasDatabaseName("IX_ShiftActivity_Schedule");
            
            builder.HasIndex(a => a.Timestamp)
                .HasDatabaseName("IX_ShiftActivity_Timestamp");
        }
    }
}
