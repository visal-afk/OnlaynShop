using Microsoft.EntityFrameworkCore;
using OnlaynShop.DAL.Context;
using OnlaynShop.DAL.Repository.Abstract;
using OnlaynShop.Domain.Enteties;

namespace OnlaynShop.DAL.Repository.Concrete;

public class ProductRepo: BaseRepo<Product>, IProductRepo
{
    public ProductRepo(OnlaynShopDbContext context) : base(context)
    {
    }

    public IEnumerable<Product> GetAllWithCategory()
    {
        return _context.Products.Include(p => p.Category).ToList();
    }
}
