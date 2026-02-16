using Microsoft.EntityFrameworkCore;
using CalendarSyncAPI.Models;

namespace CalendarSyncAPI.Data;

public class ApplicationDbContext : DbContext
{
    public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options)
        : base(options)
    {
    }

    public DbSet<Organization> Organizations => Set<Organization>();
    public DbSet<ExchangeConfiguration> ExchangeConfigurations => Set<ExchangeConfiguration>();
    public DbSet<Mailbox> Mailboxes => Set<Mailbox>();
    public DbSet<SalesforceConfiguration> SalesforceConfigurations => Set<SalesforceConfiguration>();
    public DbSet<SyncLog> SyncLogs => Set<SyncLog>();
    public DbSet<FieldMapping> FieldMappings => Set<FieldMapping>();
    public DbSet<SyncItem> SyncItems => Set<SyncItem>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        modelBuilder.Entity<Organization>(e =>
        {
            e.HasKey(x => x.Id);
            e.Property(x => x.Name).HasMaxLength(200).IsRequired();
            e.Property(x => x.SubscriptionTier).HasMaxLength(50);
            e.HasIndex(x => x.Name);
        });

        modelBuilder.Entity<ExchangeConfiguration>(e =>
        {
            e.HasKey(x => x.Id);
            e.HasOne(x => x.Organization)
                .WithMany(o => o.ExchangeConfigurations)
                .HasForeignKey(x => x.OrganizationId)
                .OnDelete(DeleteBehavior.Cascade);
            e.Property(x => x.ServerUrl).HasMaxLength(500);
            e.Property(x => x.AuthType).HasMaxLength(20);
        });

        modelBuilder.Entity<Mailbox>(e =>
        {
            e.HasKey(x => x.Id);
            e.HasOne(x => x.Organization)
                .WithMany(o => o.Mailboxes)
                .HasForeignKey(x => x.OrganizationId)
                .OnDelete(DeleteBehavior.Cascade);
            e.Property(x => x.EmailAddress).HasMaxLength(256);
            e.Property(x => x.DisplayName).HasMaxLength(256);
            e.Property(x => x.MailboxType).HasMaxLength(20);
            e.Property(x => x.SyncStatus).HasMaxLength(20);
        });

        modelBuilder.Entity<SalesforceConfiguration>(e =>
        {
            e.HasKey(x => x.Id);
            e.HasOne(x => x.Organization)
                .WithMany(o => o.SalesforceConfigurations)
                .HasForeignKey(x => x.OrganizationId)
                .OnDelete(DeleteBehavior.Cascade);
            e.Property(x => x.InstanceUrl).HasMaxLength(500);
            e.Property(x => x.ClientId).HasMaxLength(200);
        });

        modelBuilder.Entity<SyncLog>(e =>
        {
            e.HasKey(x => x.Id);
            e.HasOne(x => x.Organization)
                .WithMany(o => o.SyncLogs)
                .HasForeignKey(x => x.OrganizationId)
                .OnDelete(DeleteBehavior.Cascade);
            e.HasOne(x => x.Mailbox)
                .WithMany(m => m.SyncLogs)
                .HasForeignKey(x => x.MailboxId)
                .OnDelete(DeleteBehavior.SetNull);
            e.Property(x => x.SyncType).HasMaxLength(50);
            e.Property(x => x.Status).HasMaxLength(20);
        });

        modelBuilder.Entity<FieldMapping>(e =>
        {
            e.HasKey(x => x.Id);
            e.HasOne(x => x.Organization)
                .WithMany(o => o.FieldMappings)
                .HasForeignKey(x => x.OrganizationId)
                .OnDelete(DeleteBehavior.Cascade);
            e.Property(x => x.SourceField).HasMaxLength(200);
            e.Property(x => x.TargetField).HasMaxLength(200);
            e.Property(x => x.MappingType).HasMaxLength(50);
        });

        modelBuilder.Entity<SyncItem>(e =>
        {
            e.HasKey(x => x.Id);
            e.HasOne(x => x.Organization)
                .WithMany(o => o.SyncItems)
                .HasForeignKey(x => x.OrganizationId)
                .OnDelete(DeleteBehavior.Cascade);
            e.Property(x => x.ExchangeItemId).HasMaxLength(500);
            e.Property(x => x.SalesforceItemId).HasMaxLength(100);
            e.Property(x => x.ItemType).HasMaxLength(50);
            e.Property(x => x.SyncStatus).HasMaxLength(20);
        });
    }
}
