namespace OnlineStore.Domain.Models;

public class AddItemRequest
{
    public string ProductId { get; set; }
    public int Quantity { get; set; }
}
