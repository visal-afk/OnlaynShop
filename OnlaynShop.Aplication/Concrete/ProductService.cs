using OnlaynShop.Aplication.Abstract;
using OnlaynShop.DAL.UOW.Abstract;
using OnlaynShop.DAL.UOW.Concrete;
using OnlaynShop.Domain.Enteties;

namespace OnlaynShop.Aplication.Concrete;

public class ProductService : IBaseService<Product>
{
    protected IUnitOfWork _unitOfWork;
    public ProductService(IUnitOfWork unitOfWork)
    {
        _unitOfWork = unitOfWork;
    }
    public void Add(Product entity)
    {
       _unitOfWork.ProductRepo.Add(entity);
         _unitOfWork.SaveChanges();
    }

    public void Delete(int id)
    {
        _unitOfWork.ProductRepo.Delete(id);
            _unitOfWork.SaveChanges();
    }

    public IEnumerable<Product> GetAll()
    {
        return _unitOfWork.ProductRepo.GetAll();
    }
    public IEnumerable<Product> GetAllWithCategory()
    {
        return _unitOfWork.ProductRepo.GetAllWithCategory();
    }

    public Product GetById(int id)
    {
        return _unitOfWork.ProductRepo.GetById(id);
    }

    public void Update(int id)
    {
        _unitOfWork.ProductRepo.Update(id);
            _unitOfWork.SaveChanges();
    }
}
