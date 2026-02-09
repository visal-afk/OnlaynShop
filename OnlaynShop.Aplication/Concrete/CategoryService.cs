using OnlaynShop.Aplication.Abstract;
using OnlaynShop.DAL.UOW.Abstract;
using OnlaynShop.Domain.Enteties;

namespace OnlaynShop.Aplication.Concrete;

public class CategoryService : IBaseService<Category>
{
    protected readonly IUnitOfWork _unitOfWork;
    public CategoryService(IUnitOfWork unitOfWork)
    {
        _unitOfWork = unitOfWork;
    }
    public void Add(Category entity)
    {
        _unitOfWork.CategoryRepo.Add(entity);
         _unitOfWork.SaveChanges();
    }

    public void Delete(int id)
    {
        _unitOfWork.CategoryRepo.Delete(id);
            _unitOfWork.SaveChanges();
    }

    public IEnumerable<Category> GetAll()
    {
        return _unitOfWork.CategoryRepo.GetAll();
        
    }

    public Category GetById(int id)
    {
        return _unitOfWork.CategoryRepo.GetById(id);
    }

    public void Update(int id)
    {
        _unitOfWork.CategoryRepo.Update(id);
            _unitOfWork.SaveChanges();

    }
}
