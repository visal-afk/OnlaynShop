using OnlaynShop.Domain.Enteties;

namespace OnlaynShop.DAL.Repository.Abstract;

public interface IOrderRepo : IBaseRepo<Order>
{
    public IEnumerable<Order> GetAllWithProductAndCategory();

}
