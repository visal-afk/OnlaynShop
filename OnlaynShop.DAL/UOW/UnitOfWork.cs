using OnlaynShop.DAL.Context;
using OnlaynShop.DAL.Repository.Abstract;
using OnlaynShop.DAL.Repository.Concrete;

namespace OnlaynShop.DAL.UOW;

public class UnitOfWork : IUnitOfWork
{
    private readonly OnlaynShopDbContext _context;
    public UnitOfWork(OnlaynShopDbContext context)
    {
        _context = context;
    }
    private ICategoryRepo _categoryRepo;
    public ICategoryRepo CategoryRepo => _categoryRepo ??= new CategoryRepo(_context);
    private IProductRepo _productRepo;
    public IProductRepo ProductRepo => _productRepo ??= new ProductRepo(_context);

    public void Dispose()
    {
        throw new NotImplementedException();
    }

    public int SaveChanges()
    {
        throw new NotImplementedException();
    }
}
