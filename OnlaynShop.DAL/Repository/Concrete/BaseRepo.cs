using OnlaynShop.DAL.Repository.Abstract;
using OnlaynShop.Domain.Enteties;
using OnlaynShop.DAL.Context;

namespace OnlaynShop.DAL.Repository.Concrete;

public class BaseRepo<T> : IBaseRepo<T> where T : BaseEntity
{
    protected readonly OnlaynShopDbContext _context;

    public BaseRepo(OnlaynShopDbContext context)
    {
        _context = context;
    }


    public void Add(T entity)
    {
        _context.Add(entity);
        entity.CreatedDate = DateTime.Now;
    }

    public void Delete(int id)
    {
        var entity = GetById(id);
        if (entity != null)
        {
            entity.IsDeleted = true;
        }
        entity.DeletedDate = DateTime.Now;
    }

    public IEnumerable<T> GetAll()
    {
        return _context.Set<T>().Where(x => !x.IsDeleted).ToList();
    }

    public T GetById(int id)
    {
        return _context.Set<T>().FirstOrDefault(x => x.Id == id && !x.IsDeleted);
    }

    public void Update(int id)
    {
        var entity = GetById(id);
        if (entity != null)
        {
            entity.UpdatedDate = DateTime.Now;
        }
    }
}

