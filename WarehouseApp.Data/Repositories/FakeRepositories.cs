using System.Collections.Generic;
using System.Linq;
using WarehouseApp.Core.Interfaces;
using WarehouseApp.Core.Models;

namespace WarehouseApp.Data.Repositories;

public class OrganizationRepository : IRepository<Organization>
{
    private List<Organization> _items = new();
    private int _nextId = 1;
    public OrganizationRepository()
    {
        _items.Add(new Organization { Id = _nextId++, Name = "ООО Ромашка" });
        _items.Add(new Organization { Id = _nextId++, Name = "ИП Иванов" });
        _items.Add(new Organization { Id = _nextId++, Name = "ЗАО ТехноСервис" });
    }
    public IEnumerable<Organization> GetAll() => _items;
    public Organization? GetById(int id) => _items.FirstOrDefault(x => x.Id == id);
    public void Add(Organization entity) { entity.Id = _nextId++; _items.Add(entity); }
    public void Update(Organization entity) { var e = GetById(entity.Id); if (e != null) e.Name = entity.Name; }
    public void Delete(int id) { var e = GetById(id); if (e != null) _items.Remove(e); }
}

public class WarehouseRepository : IRepository<Warehouse>
{
    private List<Warehouse> _items = new();
    private int _nextId = 1;
    public WarehouseRepository()
    {
        _items.Add(new Warehouse { Id = _nextId++, Name = "Основной склад", OrganizationId = 1 });
        _items.Add(new Warehouse { Id = _nextId++, Name = "Резервный склад", OrganizationId = 1 });
        _items.Add(new Warehouse { Id = _nextId++, Name = "Склад №1", OrganizationId = 2 });
    }
    public IEnumerable<Warehouse> GetAll() => _items;
    public Warehouse? GetById(int id) => _items.FirstOrDefault(x => x.Id == id);
    public void Add(Warehouse entity) { entity.Id = _nextId++; _items.Add(entity); }
    public void Update(Warehouse entity) { var e = GetById(entity.Id); if (e != null) e.Name = entity.Name; }
    public void Delete(int id) { var e = GetById(id); if (e != null) _items.Remove(e); }
    public IEnumerable<Warehouse> GetByOrganizationId(int orgId) => _items.Where(w => w.OrganizationId == orgId);
}

public class ProductRepository : IRepository<Product>
{
    private List<Product> _items = new();
    private int _nextId = 1;
    public ProductRepository()
    {
        _items.Add(new Product { Id = _nextId++, Name = "Ноутбук", Category = "Электроника", Manufacturer = "Lenovo", Supplier = "ООО Поставка", Price = 55000, Stock = 10, Discount = 5, WarehouseId = 1 });
        _items.Add(new Product { Id = _nextId++, Name = "Мышь", Category = "Аксессуары", Manufacturer = "Logitech", Supplier = "ООО Поставка", Price = 1500, Stock = 50, Discount = 0, WarehouseId = 1 });
        _items.Add(new Product { Id = _nextId++, Name = "Клавиатура", Category = "Аксессуары", Manufacturer = "Logitech", Supplier = "ООО Поставка", Price = 3500, Stock = 20, Discount = 10, WarehouseId = 2 });
    }
    public IEnumerable<Product> GetAll() => _items;
    public Product? GetById(int id) => _items.FirstOrDefault(x => x.Id == id);
    public void Add(Product entity) { entity.Id = _nextId++; _items.Add(entity); }
    public void Update(Product entity)
    {
        var e = GetById(entity.Id);
        if (e != null) { e.Name = entity.Name; e.Category = entity.Category; e.Manufacturer = entity.Manufacturer; e.Supplier = entity.Supplier; e.Price = entity.Price; e.Stock = entity.Stock; e.Discount = entity.Discount; e.WarehouseId = entity.WarehouseId; }
    }
    public void Delete(int id) { var e = GetById(id); if (e != null) _items.Remove(e); }
    public IEnumerable<Product> GetByWarehouseId(int warehouseId) => _items.Where(p => p.WarehouseId == warehouseId);
}