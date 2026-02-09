using OnlaynShop.DAL.Context;
using OnlaynShop.DAL.Repository.Abstract;
using OnlaynShop.Domain.Enteties;

namespace OnlaynShop.DAL.Repository.Concrete;

public class UserRepo : BaseRepo<User>, IUserRepo
{
    public UserRepo(OnlaynShopDbContext context) : base(context)
    {
    }
}
