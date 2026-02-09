using OnlaynShop.DAL.Context;
using OnlaynShop.DAL.Repository.Abstract;
using OnlaynShop.DAL.Repository.Concrete;
using OnlaynShop.DAL.UOW.Abstract;

namespace OnlaynShop.DAL.UOW.Concrete;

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
    private IUserRepo _userRepo;
    public IUserRepo UserRepo => _userRepo ??=new UserRepo(_context);
    private IOrderRepo _orderRepo;
    public IOrderRepo OrderRepo => _orderRepo ??= new OrderRepo(_context);

    public void Dispose()
    {
        _context.Dispose();
    }

    public int SaveChanges()
    {
        return _context.SaveChanges();
    }
}
