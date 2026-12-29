using System.Text.Json;
using Microsoft.EntityFrameworkCore;
using Warehouse.Api.Entities;
using Warehouse.Api.Tests.Infrastructure;

namespace Warehouse.Api.Tests;

[Collection(ApiCollection.Name)]
public class UtcTests(ApiFactory api)
{
    [Fact]
    public async Task Thoi_gian_doc_tu_CSDL_la_UTC_va_JSON_co_hau_to_Z()
    {
        var user = await api.CreateUserAsync();
        var written = new DateTime(2026, 1, 15, 8, 30, 0, DateTimeKind.Utc);
        var code = $"PH-{ApiFactory.Unique()}";
        await api.WithDbAsync(db =>
        {
            db.Vouchers.Add(new Voucher
            {
                Code = code,
                Type = VoucherType.In,
                Status = VoucherStatus.Confirmed,
                CreatedById = user.Id,
                CreatedAt = written
            });
            return db.SaveChangesAsync();
        });

        var read = await api.WithDbAsync(db =>
            db.Vouchers.AsNoTracking().Where(v => v.Code == code).Select(v => v.CreatedAt).SingleAsync());

        Assert.Equal(DateTimeKind.Utc, read.Kind);
        Assert.Equal(written, read);
        Assert.Equal("\"2026-01-15T08:30:00Z\"", JsonSerializer.Serialize(read, JsonSerializerOptions.Web));
    }
}
