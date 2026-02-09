using OnlaynShop.DAL.Repository.Abstract;

namespace OnlaynShop.DAL.UOW.Abstract;

public interface IUnitOfWork: IDisposable
{
    ICategoryRepo CategoryRepo { get; }
    IProductRepo ProductRepo { get; }
    IUserRepo UserRepo { get; }
    IOrderRepo OrderRepo { get; }
    int SaveChanges();

}
