using OnlaynShop.Aplication.Abstract;
using OnlaynShop.DAL.UOW.Abstract;
using OnlaynShop.Domain.Enteties;

namespace OnlaynShop.Aplication.Concrete;

public class OrderService : IBaseService<Order>
{
    protected readonly IUnitOfWork _unitOfWork;
    public OrderService(IUnitOfWork unitOfWork)
    {
        _unitOfWork = unitOfWork;
    }
    public void Add(Order entity)
    {
        _unitOfWork.OrderRepo.Add(entity);
        _unitOfWork.SaveChanges();
    }

    public void Delete(int id)
    {
       _unitOfWork.OrderRepo.Delete(id);
        _unitOfWork.SaveChanges();
    }

    public IEnumerable<Order> GetAll()
    { 
        return _unitOfWork.OrderRepo.GetAll();
    }
    public IEnumerable<Order> GetAllWithProductAndCategory()
    {
        return _unitOfWork.OrderRepo.GetAllWithProductAndCategory();
    }


    public Order GetById(int id)
    {
        return _unitOfWork.OrderRepo.GetById(id);
    }

    public void Update(int id)
    {
        _unitOfWork.OrderRepo.Update(id);
        _unitOfWork.SaveChanges();
    }
}
