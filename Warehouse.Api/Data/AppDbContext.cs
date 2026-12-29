using Microsoft.EntityFrameworkCore;
using Warehouse.Api.Entities;

namespace Warehouse.Api.Data;

public class AppDbContext(DbContextOptions<AppDbContext> options) : DbContext(options)
{
    public DbSet<User> Users => Set<User>();
    public DbSet<Product> Products => Set<Product>();
    public DbSet<Voucher> Vouchers => Set<Voucher>();
    public DbSet<VoucherDetail> VoucherDetails => Set<VoucherDetail>();

    protected override void ConfigureConventions(ModelConfigurationBuilder builder)
    {
        builder.Properties<decimal>().HavePrecision(18, 2);
        builder.Properties<DateTime>().HaveConversion<UtcDateTimeConverter>();
    }

    protected override void OnModelCreating(ModelBuilder builder)
    {
        builder.Entity<User>(e =>
        {
            e.Property(x => x.Username).HasMaxLength(50);
            e.Property(x => x.PasswordHash).HasMaxLength(500);
            e.Property(x => x.FullName).HasMaxLength(100);
            e.Property(x => x.Role).HasConversion<string>().HasMaxLength(20);
            e.HasIndex(x => x.Username).IsUnique();
        });

        builder.Entity<Product>(e =>
        {
            e.Property(x => x.Sku).HasMaxLength(50);
            e.Property(x => x.Name).HasMaxLength(200);
            e.Property(x => x.Unit).HasMaxLength(20);
            e.HasIndex(x => x.Sku).IsUnique();
            e.ToTable(t =>
            {
                t.HasCheckConstraint("CK_Products_CurrentStock", "[CurrentStock] >= 0");
                t.HasCheckConstraint("CK_Products_MinStock", "[MinStock] >= 0");
            });
        });

        builder.Entity<Voucher>(e =>
        {
            e.Property(x => x.Code).HasMaxLength(30);
            e.Property(x => x.Type).HasConversion<string>().HasMaxLength(10);
            e.Property(x => x.Status).HasConversion<string>().HasMaxLength(20);
            e.Property(x => x.PartnerName).HasMaxLength(200);
            e.Property(x => x.Note).HasMaxLength(500);
            e.HasIndex(x => x.Code).IsUnique();
            e.HasOne(x => x.CreatedBy).WithMany()
                .HasForeignKey(x => x.CreatedById).OnDelete(DeleteBehavior.Restrict);
            e.ToTable(t =>
            {
                t.HasCheckConstraint("CK_Vouchers_Type", InList<VoucherType>("Type"));
                t.HasCheckConstraint("CK_Vouchers_Status", InList<VoucherStatus>("Status"));
            });
        });

        builder.Entity<VoucherDetail>(e =>
        {
            e.HasOne(x => x.Voucher).WithMany(x => x.Details)
                .HasForeignKey(x => x.VoucherId).OnDelete(DeleteBehavior.Cascade);
            e.HasOne(x => x.Product).WithMany()
                .HasForeignKey(x => x.ProductId).OnDelete(DeleteBehavior.Restrict);
            // Một sản phẩm chỉ xuất hiện một dòng trong mỗi phiếu
            e.HasIndex(x => new { x.VoucherId, x.ProductId }).IsUnique();
            e.ToTable(t =>
            {
                t.HasCheckConstraint("CK_VoucherDetails_Quantity", "[Quantity] > 0");
                t.HasCheckConstraint("CK_VoucherDetails_UnitPrice", "[UnitPrice] >= 0");
            });
        });
    }

    // Thêm giá trị enum mới thì check constraint đổi theo, cần tạo migration
    private static string InList<TEnum>(string column) where TEnum : struct, Enum =>
        $"[{column}] IN ({string.Join(", ", Enum.GetNames<TEnum>().Select(n => $"'{n}'"))})";
}
