namespace OnlineStore.Domain.Models;

public class BasketItem
{
    public string ItemId { get; set; }
    public string Name { get; set; }
    public decimal UnitPrice { get; set; }
    public int Quantity { get; set; }
    public bool IsDiscounted { get; set; }
}
