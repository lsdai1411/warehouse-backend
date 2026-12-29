namespace Warehouse.Api.Entities;

public class Product
{
    public int Id { get; set; }
    public required string Sku { get; set; }
    public required string Name { get; set; }
    public required string Unit { get; set; }
    public decimal MinStock { get; set; }
    public decimal CurrentStock { get; set; }
    public bool IsActive { get; set; } = true;
}
