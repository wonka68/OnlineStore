using OnlineStore.Domain.Models;

namespace OnlineStore.Services.Interfaces;

public interface IProductCatalog
{
    Product GetProductById(string id);
    List<Product> GetAllProducts();
}
