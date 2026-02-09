namespace OnlaynShop.Domain.Enteties;

public class Order : BaseEntity
{
    public DateTime OrderDate { get; set; }
    public int UserId { get; set; }
    public User User { get; set; }
    public decimal TotalPrice { get; set; }
    public IEnumerable<Product> Products { get; set; }


}
