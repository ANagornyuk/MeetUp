namespace MeetUp.Core.Entities;

public class Order
{
    public long Id { get; set; }
    public long? ClientId { get; set; }
    public ICollection<Product>? Products { get; set; }
}