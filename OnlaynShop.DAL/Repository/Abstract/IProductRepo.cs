using OnlaynShop.Domain.Enteties;

namespace OnlaynShop.DAL.Repository.Abstract;

public interface IProductRepo: IBaseRepo<Product>
{
    public IEnumerable<Product> GetAllWithCategory();
}
