using OnlineStore.Domain.Models;
using OnlineStore.Services.Interfaces;

namespace OnlineStore.Services.Implementation;

public class StoreService : IStoreService
{
    private readonly Basket _basket;
    private readonly IProductCatalog _productCatalog;

    public StoreService(IProductCatalog productCatalog, Basket basket)
    {
        _productCatalog = productCatalog;
        _basket = basket;
    }

    public void AddItem(string productId, int quantity)
    {
        var product = _productCatalog.GetProductById(productId);
        if (product == null)
        {
            throw new Exception("Product not found");
        }

        var existing = _basket.Items.FirstOrDefault(i => i.ItemId == product.Id);
        if (existing != null)
        {
            existing.Quantity += quantity;
        }
        else
        {
            _basket.Items.Add(new BasketItem
            {
                ItemId = product.Id,
                Name = product.Name,
                UnitPrice = product.Price,
                Quantity = quantity,
                IsDiscounted = product.IsDiscounted
            });
        }
    }

    public void AddItems(List<AddItemRequest> items)
    {
        foreach (var item in items)
        {
            AddItem(item.ProductId, item.Quantity);
        }
    }

    public void ApplyDiscountCode(DiscountCode code)
    {
        _basket.DiscountCode = code;
    }

    public decimal GetShippingCost() 
        => _basket.ShippingCountry == Country.UK ? 5 : 15;

    public decimal GetTotal(bool includeVAT)
    {
        decimal total = 0;
        foreach (var item in _basket.Items)
        {
            var price = item.UnitPrice * item.Quantity;
            if (!item.IsDiscounted && _basket.DiscountCode != null)
            {
                price *= (1 - _basket.DiscountCode.Percentage / 100);
            }
            total += price;
        }
        if (includeVAT)
        {
            total *= 1.2m; 
        }

        total += GetShippingCost();
        return total;
    }

    public void RemoveItem(string itemId)
    {
        _basket.Items.RemoveAll(i => i.ItemId == itemId);
    }
}
