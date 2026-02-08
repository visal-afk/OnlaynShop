namespace OnlaynShop.Domain.Enteties;

public class Category: BaseEntity
{
    public string Name { get; set; }
    public ICollection<Product> Products { get; set; }
}
