using Microsoft.EntityFrameworkCore;
using Warehouse.Api.Data;
using Warehouse.Api.Entities;
using Warehouse.Api.Tests.Infrastructure;

namespace Warehouse.Api.Tests;

[Collection(ApiCollection.Name)]
public class DatabaseConstraintTests(ApiFactory api)
{
    [Theory]
    [InlineData(-1, 0, "CK_Products_MinStock")]
    [InlineData(0, -1, "CK_Products_CurrentStock")]
    public Task Ton_kho_khong_duoc_am(int minStock, int currentStock, string constraint) =>
        AssertRejectedAsync(constraint, db =>
        {
            var product = NewProduct();
            product.MinStock = minStock;
            product.CurrentStock = currentStock;
            db.Products.Add(product);
            return Task.CompletedTask;
        });

    [Theory]
    [InlineData(0, 1, "CK_VoucherDetails_Quantity")]
    [InlineData(1, -1, "CK_VoucherDetails_UnitPrice")]
    public async Task So_luong_va_don_gia_phai_hop_le(int quantity, int unitPrice, string constraint)
    {
        var voucher = await NewVoucherAsync();

        await AssertRejectedAsync(constraint, db =>
        {
            voucher.Details.Add(new VoucherDetail { Product = NewProduct(), Quantity = quantity, UnitPrice = unitPrice });
            db.Vouchers.Add(voucher);
            return Task.CompletedTask;
        });
    }

    [Fact]
    public async Task Mot_phieu_khong_co_hai_dong_cung_san_pham()
    {
        var voucher = await NewVoucherAsync();

        await AssertRejectedAsync("IX_VoucherDetails_VoucherId_ProductId", db =>
        {
            var product = NewProduct();
            voucher.Details.Add(new VoucherDetail { Product = product, Quantity = 1 });
            voucher.Details.Add(new VoucherDetail { Product = product, Quantity = 2 });
            db.Vouchers.Add(voucher);
            return Task.CompletedTask;
        });
    }

    [Fact]
    public async Task Sku_khong_duoc_trung()
    {
        await AssertRejectedAsync("IX_Products_Sku", db =>
        {
            var first = NewProduct();
            var second = NewProduct();
            second.Sku = first.Sku;
            db.Products.AddRange(first, second);
            return Task.CompletedTask;
        });
    }

    [Theory]
    [InlineData("Type", "CK_Vouchers_Type")]
    [InlineData("Status", "CK_Vouchers_Status")]
    public async Task Type_va_Status_chi_nhan_gia_tri_da_khai_bao(string column, string constraint)
    {
        var voucher = await NewVoucherAsync();

        var error = await Assert.ThrowsAnyAsync<Exception>(() => api.WithDbAsync(async db =>
        {
            db.Vouchers.Add(voucher);
            await db.SaveChangesAsync();
#pragma warning disable EF1002 // tên cột lấy từ InlineData ở trên
            return await db.Database.ExecuteSqlRawAsync(
                $"UPDATE Vouchers SET [{column}] = 'abc' WHERE Id = {voucher.Id}");
#pragma warning restore EF1002
        }));

        Assert.Contains(constraint, error.Message);
    }

    private static Product NewProduct() =>
        new() { Sku = $"SP-{ApiFactory.Unique()}", Name = "Sản phẩm test", Unit = "cái" };

    private async Task<Voucher> NewVoucherAsync()
    {
        var user = await api.CreateUserAsync();
        return new Voucher
        {
            Code = $"PH-{ApiFactory.Unique()}",
            Type = VoucherType.In,
            Status = VoucherStatus.Confirmed,
            CreatedById = user.Id
        };
    }

    private async Task AssertRejectedAsync(string constraint, Func<AppDbContext, Task> arrange)
    {
        var error = await Assert.ThrowsAsync<DbUpdateException>(() => api.WithDbAsync(async db =>
        {
            await arrange(db);
            return await db.SaveChangesAsync();
        }));

        Assert.Contains(constraint, error.InnerException!.Message);
    }
}
