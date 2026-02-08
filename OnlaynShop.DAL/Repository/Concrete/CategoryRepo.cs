using OnlaynShop.DAL.Context;
using OnlaynShop.DAL.Repository.Abstract;
using OnlaynShop.Domain.Enteties;

namespace OnlaynShop.DAL.Repository.Concrete;

public class CategoryRepo: BaseRepo<Category>, ICategoryRepo
{
    public CategoryRepo(OnlaynShopDbContext context) : base(context)
    {
    }

}
