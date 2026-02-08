namespace OnlaynShop.DAL.Repository.Abstract;

public interface IBaseRepo<T> where T : class
{
    IEnumerable<T> GetAll();
    T GetById(int id);
    void Add(T entity);
    void Update(int id);
    void Delete(int id);

}
