namespace OnlineStore.Domain.Models;

public class Product
{
    public string Id { get; set; }
    public string Name { get; set; }
    public decimal Price { get; set; }
    public bool IsDiscounted { get; set; }
}
