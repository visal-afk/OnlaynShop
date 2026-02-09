using OnlaynShop.DAL.Context;
using OnlaynShop.DAL.Repository.Abstract;
using OnlaynShop.Domain.Enteties;

namespace OnlaynShop.DAL.Repository.Concrete;

public class OrderRepo : BaseRepo<Order>, IOrderRepo
{
    public OrderRepo(OnlaynShopDbContext context) : base(context)
    {
    }
}
