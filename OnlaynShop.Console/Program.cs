using OnlaynShop.Aplication.Abstract;
using OnlaynShop.Aplication.Concrete;
using OnlaynShop.DAL.Context;
using OnlaynShop.DAL.UOW.Abstract;
using OnlaynShop.DAL.UOW.Concrete;

using var DbContext = new OnlaynShopDbContext();
IUnitOfWork unitOfWork = new UnitOfWork(DbContext);
IAuthService authService = new AuthService(unitOfWork);
while (true)
{
    Console.Write("1.SingUp 2.LogIn" +"\n"+
        "Choice:");
    var choice = Console.ReadLine();
    switch (choice)
    {
        case "1":
            Console.Write("Name:");
            var name = Console.ReadLine();
            Console.Write("Surname:");
            var surname = Console.ReadLine();
            Console.Write("Username:");
            var username = Console.ReadLine();
            Console.Write("Password:");
            var password = Console.ReadLine();
            try
            {
                authService.SignUp(name, surname, username, password);
                Console.WriteLine("Qeydiyyat ugurlu oldu.");
            }
            catch (Exception ex)
            {
                Console.WriteLine(ex.Message);
            }
            break;
        case "2":
            Console.Write("Username:");
            var loginUsername = Console.ReadLine();
            Console.Write("Password:");
            var loginPassword = Console.ReadLine();
            try
            {
                authService.LogIn(loginUsername, loginPassword);
                Console.WriteLine("Daxil olma ugurlu oldu.");
            }
            catch (Exception ex)
            {
                Console.WriteLine(ex.Message);
            }
            break;
        default:
            Console.WriteLine("Yanlish secim.");
            break;
    }

}