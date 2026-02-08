using OnlaynShop.DAL.Repository.Abstract;

namespace OnlaynShop.DAL.UOW;

public interface IUnitOfWork: IDisposable
{
    ICategoryRepo CategoryRepo { get; }
    IProductRepo ProductRepo { get; }
    int SaveChanges();

}
