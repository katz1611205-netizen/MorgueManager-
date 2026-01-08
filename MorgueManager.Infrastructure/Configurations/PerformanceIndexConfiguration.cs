using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using MorgueManager.Core.Entities;

namespace MorgueManager.Infrastructure.Configurations;

/// <summary>
/// Performance Indexes Configuration - Phase 9
/// </summary>
public class PerformanceIndexConfiguration : IEntityTypeConfiguration<Corpse>
{
    public void Configure(EntityTypeBuilder<Corpse> builder)
    {
        // Index for date range queries (most common in reports)
        builder.HasIndex(c => c.ReceptionTime)
            .HasDatabaseName("IX_Corpses_ReceptionTime");

        // Composite index for status + date queries
        builder.HasIndex(c => new { c.Status, c.ReceptionTime })
            .HasDatabaseName("IX_Corpses_Status_ReceptionTime");

        // Index for handover queries
        builder.HasIndex(c => c.HandoverTime)
            .HasDatabaseName("IX_Corpses_HandoverTime")
            .HasFilter("[HandoverTime] IS NOT NULL");

        // Index for storage lookup
        builder.HasIndex(c => c.StorageId)
            .HasDatabaseName("IX_Corpses_StorageId")
            .HasFilter("[StorageId] IS NOT NULL");

        // Index for cause of death grouping
        builder.HasIndex(c => c.CauseOfDeath)
            .HasDatabaseName("IX_Corpses_CauseOfDeath")
            .HasFilter("[CauseOfDeath] IS NOT NULL");
    }
}

public class StoragePerformanceIndexConfiguration : IEntityTypeConfiguration<Storage>
{
    public void Configure(EntityTypeBuilder<Storage> builder)
    {
        // Index for zone grouping
        builder.HasIndex(s => s.Zone)
            .HasDatabaseName("IX_Storages_Zone");

        // Index for state filtering
        builder.HasIndex(s => s.State)
            .HasDatabaseName("IX_Storages_State");

        // Composite index for zone + state queries
        builder.HasIndex(s => new { s.Zone, s.State })
            .HasDatabaseName("IX_Storages_Zone_State");
    }
}

public class MaintenanceLogPerformanceIndexConfiguration : IEntityTypeConfiguration<MaintenanceLog>
{
    public void Configure(EntityTypeBuilder<MaintenanceLog> builder)
    {
        // Index for date range queries
        builder.HasIndex(m => m.StartDate)
            .HasDatabaseName("IX_MaintenanceLogs_StartDate");

        builder.HasIndex(m => m.EndDate)
            .HasDatabaseName("IX_MaintenanceLogs_EndDate")
            .HasFilter("[EndDate] IS NOT NULL");
    }
}
