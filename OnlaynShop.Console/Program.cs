using OnlaynShop.Aplication.Abstract;
using OnlaynShop.Aplication.Concrete;
using OnlaynShop.DAL.Context;
using OnlaynShop.DAL.UOW.Abstract;
using OnlaynShop.DAL.UOW.Concrete;
using OnlaynShop.Domain.Enteties;

using var DbContext = new OnlaynShopDbContext();
IUnitOfWork unitOfWork = new UnitOfWork(DbContext);
IAuthService authService = new AuthService(unitOfWork);

var productService = new ProductService(unitOfWork);
var orderService = new OrderService(unitOfWork);

//unitOfWork.OrderRepo.Add(new Order
//{
//    Products = new List<Product>
//    {
//        new Product { Name = "Product 1", Price = 10, Category = new Category { Name = "Category 1" } },
//        new Product { Name = "Product 2", Price = 20, Category = new Category { Name = "Category 2" } }
//    }
//});
//unitOfWork.SaveChanges();

orderService.GetAllWithProductAndCategory().ToList().ForEach(o =>
{
    Console.WriteLine($"Order ID: {o.Id}");
    foreach (var product in o.Products)
    {
        Console.WriteLine($"  Product ID: {product.Id}, Product Name: {product.Name}, Category Name: {product.Category.Name}");
    }
});
