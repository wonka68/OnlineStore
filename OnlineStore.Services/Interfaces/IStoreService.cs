using OnlineStore.Domain.Models;

namespace OnlineStore.Services.Interfaces;

public interface IStoreService
{
    void AddItem(string productId, int quantity);
    void AddItems(List<AddItemRequest> items);
    void RemoveItem(string itemId);
    void ApplyDiscountCode(DiscountCode code);
    decimal GetTotal(bool includeVAT);
    decimal GetShippingCost();
}
