using OnlaynShop.Domain.Enteties;

namespace OnlaynShop.Aplication.Abstract;

public interface IBaseService<T> where T : BaseEntity
{
    IEnumerable<T> GetAll();
    T GetById(int id);
    void Add(T entity);
    void Update(int id);
    void Delete(int id);

}
