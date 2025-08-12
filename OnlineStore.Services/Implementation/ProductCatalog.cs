using OnlineStore.Domain.Models;
using OnlineStore.Services.Interfaces;
using System.Reflection;
using System.Text.Json;

namespace OnlineStore.Services.Implementation;

public class ProductCatalog : IProductCatalog
{
    private readonly List<Product> _products;

    public ProductCatalog()
    {
        var path = Path.GetDirectoryName(Assembly.GetExecutingAssembly().Location);
        var file = Path.Combine(path, "products.json");
        var json = File.ReadAllText(file);
        _products = JsonSerializer.Deserialize<List<Product>>(json);
    }

    public Product GetProductById(string id) =>
        _products.FirstOrDefault(p => p.Id == id);

    public List<Product> GetAllProducts() => _products;
}
