using OnlineStore.Domain.Models;

namespace OnlineStore.Services.Implementation;

public enum Country { UK, Other }

public class Basket
{
    public List<BasketItem> Items { get; set; } = new();
    public DiscountCode DiscountCode { get; set; }
    public Country ShippingCountry { get; set; } = Country.UK;
}
