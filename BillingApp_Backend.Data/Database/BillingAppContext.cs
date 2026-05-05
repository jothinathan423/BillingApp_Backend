using System;
using System.Collections.Generic;
using BillingApp_Backend.Data.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;

namespace BillingApp_Backend.Data.Database;

public partial class BillingAppContext : DbContext
{
    private readonly IConfiguration _config;

    public BillingAppContext()
    {
    }

    public BillingAppContext(DbContextOptions<BillingAppContext> options, IConfiguration configuration)
        : base(options)
    {
        _config = configuration;
    }

    public virtual DbSet<AppRole> AppRoles { get; set; }

    public virtual DbSet<AppUser> AppUsers { get; set; }

    public virtual DbSet<Billing> Billings { get; set; }

    public virtual DbSet<Category> Categories { get; set; }

    public virtual DbSet<Document> Documents { get; set; }

    public virtual DbSet<ExternalApilog> ExternalApilogs { get; set; }

    public virtual DbSet<MenuItem> MenuItems { get; set; }

    public virtual DbSet<Order> Orders { get; set; }

    public virtual DbSet<Organization> Organizations { get; set; }

    public virtual DbSet<Subscription> Subscriptions { get; set; }

    protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        => optionsBuilder.UseSqlServer(_config.GetConnectionString("DatabaseCon"));

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<AppRole>(entity =>
        {
            entity.HasKey(e => e.Roleid);

            entity.HasIndex(e => e.RoleGuid, "IX_AppRoles_RoleGuid").IsUnique();

            entity.HasIndex(e => e.RoleName, "IX_AppRoles_RoleName").IsUnique();

            entity.Property(e => e.CreatedAt).HasDefaultValueSql("(getdate())");
            entity.Property(e => e.IsActive).HasDefaultValue(true);
            entity.Property(e => e.IsDeleted).HasDefaultValue(false);
            entity.Property(e => e.RoleGuid).HasDefaultValueSql("(newsequentialid())");
        });

        modelBuilder.Entity<AppUser>(entity =>
        {
            entity.ToTable(tb => tb.HasTrigger("AppUser_Username_Trg"));

            entity.HasIndex(e => new { e.MobileNumber, e.EmailId, e.OrganizationId }, "IX_AppUsers_MobileNumber_EmailId_OrganizationId").IsUnique();

            entity.HasIndex(e => e.OrganizationId, "IX_AppUsers_OrganizationId");

            entity.HasIndex(e => e.RoleId, "IX_AppUsers_RoleId");

            entity.Property(e => e.CreatedAt).HasDefaultValueSql("(getdate())");
            entity.Property(e => e.IsActive).HasDefaultValue(true);
            entity.Property(e => e.IsDeleted).HasDefaultValue(false);

            entity.HasOne(d => d.Document).WithMany(p => p.AppUsers)
                .HasForeignKey(d => d.DocumentId)
                .HasConstraintName("FK_AppUsers_DocumentUploads_DocUploadId");

            entity.HasOne(d => d.Organization).WithMany(p => p.AppUsers).HasForeignKey(d => d.OrganizationId);

            entity.HasOne(d => d.Role).WithMany(p => p.AppUsers).HasForeignKey(d => d.RoleId);
        });

        modelBuilder.Entity<Billing>(entity =>
        {
            entity.HasKey(e => e.BillingId).HasName("PK__Billings__F1656DF3AE88FABE");

            entity.Property(e => e.Amount).HasColumnType("decimal(18, 2)");
            entity.Property(e => e.CreatedAt)
                .HasDefaultValueSql("(getdate())")
                .HasColumnType("datetime");

            entity.HasOne(d => d.Organization).WithMany(p => p.Billings)
                .HasForeignKey(d => d.OrganizationId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK__Billings_Organizations");
        });

        modelBuilder.Entity<Category>(entity =>
        {
            entity.HasKey(e => e.CategoryId).HasName("PK_Category");

            entity.ToTable(tb => tb.HasTrigger("categoryCode_insert_trg"));

            entity.HasIndex(e => e.CategoryCode, "IX_Categories_CategoryCode").IsUnique();

            entity.HasIndex(e => e.OrganizationId, "IX_Categories_OrganizationId");

            entity.Property(e => e.CreatedAt).HasDefaultValueSql("(getdate())");
            entity.Property(e => e.IsActive).HasDefaultValue(true);
            entity.Property(e => e.IsDeleted).HasDefaultValue(false);

            entity.HasOne(d => d.Document).WithMany(p => p.Categories)
                .HasForeignKey(d => d.DocumentId)
                .HasConstraintName("FK_Categories_DocumentUploads_DocUploadId");

            entity.HasOne(d => d.Organization).WithMany(p => p.Categories).HasForeignKey(d => d.OrganizationId);
        });

        modelBuilder.Entity<Document>(entity =>
        {
            entity.HasKey(e => e.DocumentId).HasName("PK_DocumentUpload");

            entity.Property(e => e.ContentType).HasMaxLength(100);
            entity.Property(e => e.CreatedAt).HasDefaultValueSql("(getdate())");
            entity.Property(e => e.DocName).HasMaxLength(100);
            entity.Property(e => e.FolderName).HasMaxLength(500);
            entity.Property(e => e.IsActive).HasDefaultValue(true);
            entity.Property(e => e.IsDeleted).HasDefaultValue(false);

            entity.HasOne(d => d.Organization).WithMany(p => p.Documents)
                .HasForeignKey(d => d.OrganizationId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_Documents_Organizations_OganizationId");
        });

        modelBuilder.Entity<ExternalApilog>(entity =>
        {
            entity.HasKey(e => e.LogId);

            entity.Property(e => e.CreatedAt).HasDefaultValueSql("(getdate())");
            entity.Property(e => e.IsActive).HasDefaultValue(true);
            entity.Property(e => e.IsDeleted).HasDefaultValue(false);
        });

        modelBuilder.Entity<MenuItem>(entity =>
        {
            entity.ToTable(tb => tb.HasTrigger("MenuItems_MenuItemCode_Trg"));

            entity.HasIndex(e => e.CategoryId, "IX_MenuItems_CategoryId");

            entity.HasIndex(e => e.MenuItemCode, "IX_MenuItems_MenuItemCode").IsUnique();

            entity.Property(e => e.CreatedAt).HasDefaultValueSql("(getdate())");
            entity.Property(e => e.IsActive).HasDefaultValue(true);
            entity.Property(e => e.IsDeleted).HasDefaultValue(false);
            entity.Property(e => e.ItemPrice).HasColumnType("decimal(10, 2)");

            entity.HasOne(d => d.Category).WithMany(p => p.MenuItems)
                .HasForeignKey(d => d.CategoryId)
                .OnDelete(DeleteBehavior.ClientSetNull);

            entity.HasOne(d => d.Document).WithMany(p => p.MenuItems)
                .HasForeignKey(d => d.DocumentId)
                .HasConstraintName("FK_MenuItems_DocumentUploads_DocUploadId");
        });

        modelBuilder.Entity<Order>(entity =>
        {
            entity.HasKey(e => e.OrderId).HasName("PK__Orders__C3905BCFCCFAD53E");

            entity.Property(e => e.Amount).HasColumnType("decimal(10, 2)");
            entity.Property(e => e.CreatedAt)
                .HasDefaultValueSql("(getdate())")
                .HasColumnType("datetime");
            entity.Property(e => e.Price).HasColumnType("decimal(10, 2)");

            entity.HasOne(d => d.Billing).WithMany(p => p.Orders)
                .HasForeignKey(d => d.BillingId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_Orders_Billings");

            entity.HasOne(d => d.MenuItem).WithMany(p => p.Orders)
                .HasForeignKey(d => d.MenuItemId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_Orders_MenuItems");
        });

        modelBuilder.Entity<Organization>(entity =>
        {
            entity.ToTable(tb => tb.HasTrigger("trg_Organizations_Insert"));

            entity.HasIndex(e => new { e.ContactNo, e.SpocemailId, e.OrganizationName }, "IX_Organizations_ContactNo_SPOCEmailId_OrganizationName").IsUnique();

            entity.HasIndex(e => e.OrganizationCode, "IX_Organizations_OrganizationCode").IsUnique();

            entity.Property(e => e.CreatedAt).HasDefaultValueSql("(getdate())");
            entity.Property(e => e.IsActive).HasDefaultValue(true);
            entity.Property(e => e.IsDeleted).HasDefaultValue(false);
            entity.Property(e => e.SpocemailId).HasColumnName("SPOCEmailId");
            entity.Property(e => e.Spocname).HasColumnName("SPOCName");
        });

        modelBuilder.Entity<Subscription>(entity =>
        {
            entity.HasIndex(e => e.OrganizationId, "IX_Subscriptions_OrganizationId");

            entity.Property(e => e.CreatedAt).HasDefaultValueSql("(getdate())");
            entity.Property(e => e.IsActive).HasDefaultValue(true);
            entity.Property(e => e.IsDeleted).HasDefaultValue(false);

            entity.HasOne(d => d.Organization).WithMany(p => p.Subscriptions).HasForeignKey(d => d.OrganizationId);
        });

        OnModelCreatingPartial(modelBuilder);
    }

    partial void OnModelCreatingPartial(ModelBuilder modelBuilder);
}
