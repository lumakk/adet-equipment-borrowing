using EquipmentBorrowing.Models;
using Microsoft.EntityFrameworkCore;

namespace EquipmentBorrowing.Data;

public class AppDbContext : DbContext
{
    public AppDbContext(DbContextOptions<AppDbContext> options) : base(options) { }

    public DbSet<Category> Categories => Set<Category>();
    public DbSet<Equipment> Equipment => Set<Equipment>();
    public DbSet<Borrower> Borrowers => Set<Borrower>();
    public DbSet<BorrowRecord> BorrowRecords => Set<BorrowRecord>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        modelBuilder.Entity<Category>(e =>
        {
            e.Property(c => c.Name).UseCollation("NOCASE");
            e.HasIndex(c => c.Name).IsUnique();
        });

        modelBuilder.Entity<Equipment>(e =>
        {
            e.Property(x => x.AssetTag).UseCollation("NOCASE");
            e.HasIndex(x => x.AssetTag).IsUnique();
            e.Property(x => x.Condition).HasConversion<string>();
            e.Property(x => x.Status).HasConversion<string>();
            e.HasOne(x => x.Category)
                .WithMany(c => c.Equipment)
                .HasForeignKey(x => x.CategoryId)
                .OnDelete(DeleteBehavior.Restrict);
        });

        modelBuilder.Entity<Borrower>(e =>
        {
            e.Property(b => b.IdNumber).UseCollation("NOCASE");
            e.HasIndex(b => b.IdNumber).IsUnique();
            e.Property(b => b.BorrowerType).HasConversion<string>();
        });

        modelBuilder.Entity<BorrowRecord>(e =>
        {
            e.Property(r => r.ConditionOnReturn).HasConversion<string>();
            e.HasOne(r => r.Equipment)
                .WithMany(x => x.BorrowRecords)
                .HasForeignKey(r => r.EquipmentId)
                .OnDelete(DeleteBehavior.Restrict);
            e.HasOne(r => r.Borrower)
                .WithMany(b => b.BorrowRecords)
                .HasForeignKey(r => r.BorrowerId)
                .OnDelete(DeleteBehavior.Restrict);
        });
    }
}
