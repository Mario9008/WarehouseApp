namespace WarehouseApp.Core.Models;

public class Organization
{
    public int Id { get; set; }
    public string Name { get; set; } = string.Empty;
}

public class Warehouse
{
    public int Id { get; set; }
    public string Name { get; set; } = string.Empty;
    public int OrganizationId { get; set; }
}

public class Product
{
    public int Id { get; set; }
    public string Name { get; set; } = string.Empty;
    public string Category { get; set; } = string.Empty;
    public string Manufacturer { get; set; } = string.Empty;
    public string Supplier { get; set; } = string.Empty;
    public decimal Price { get; set; }
    public int Stock { get; set; }
    public decimal Discount { get; set; }
    public string? ImagePath { get; set; }
    public int WarehouseId { get; set; }
}