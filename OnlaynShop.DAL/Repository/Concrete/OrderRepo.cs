using Microsoft.EntityFrameworkCore;
using OnlaynShop.DAL.Context;
using OnlaynShop.DAL.Repository.Abstract;
using OnlaynShop.Domain.Enteties;

namespace OnlaynShop.DAL.Repository.Concrete;

public class OrderRepo : BaseRepo<Order>, IOrderRepo
{
    public OrderRepo(OnlaynShopDbContext context) : base(context)
    {
    }

    public IEnumerable<Order> GetAllWithProductAndCategory()
    {
        return _context.Orders.Include(o => o.Products).ThenInclude(p => p.Category).ToList();

    }



}
