namespace Warehouse.Api.Entities;

public class Voucher
{
    public int Id { get; set; }
    public required string Code { get; set; }
    public required VoucherType Type { get; set; }
    public required VoucherStatus Status { get; set; }
    public string? PartnerName { get; set; }
    public string? Note { get; set; }
    public int CreatedById { get; set; }
    public User CreatedBy { get; set; } = null!;
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    public List<VoucherDetail> Details { get; set; } = [];
}
