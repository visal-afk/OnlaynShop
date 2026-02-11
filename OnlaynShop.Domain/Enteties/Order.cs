namespace OnlaynShop.Domain.Enteties;

public class Order : BaseEntity
{
    public DateTime OrderDate { get; set; } = DateTime.Now;
    public int UserId { get; set; }
    public User User { get; set; }
    public decimal TotalPrice { get; set; }
    public ICollection<Product> Products { get; set; }
    
}
