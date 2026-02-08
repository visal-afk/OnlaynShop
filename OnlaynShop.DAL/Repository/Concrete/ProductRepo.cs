using OnlaynShop.DAL.Context;
using OnlaynShop.DAL.Repository.Abstract;
using OnlaynShop.Domain.Enteties;

namespace OnlaynShop.DAL.Repository.Concrete;

public class ProductRepo: BaseRepo<Product>, IProductRepo
{
    public ProductRepo(OnlaynShopDbContext context) : base(context)
    {
    }

}
