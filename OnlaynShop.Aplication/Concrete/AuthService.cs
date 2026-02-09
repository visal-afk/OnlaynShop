using OnlaynShop.Aplication.Abstract;
using OnlaynShop.DAL.UOW.Abstract;
using System.Security.Cryptography;
namespace OnlaynShop.Aplication.Concrete;
public static class PasswordHasher
{
    public static string HashPassword(string password)
    {
        using (var sha256 = SHA256.Create())
        {
            var bytes = System.Text.Encoding.UTF8.GetBytes(password);
            var hash = sha256.ComputeHash(bytes);
            return Convert.ToBase64String(hash);
        }
    }
}
public class AuthService : IAuthService
{
    private readonly IUnitOfWork _unitOfWork;
    public AuthService(IUnitOfWork unitOfWork)
    {
        _unitOfWork = unitOfWork;
    }

    public void SignUp(string name, string surname, string username, string password)
    {
        var user = _unitOfWork.UserRepo.GetAll().FirstOrDefault(u => u.Username == username);
        if (user != null)
        {
            throw new Exception("Bu username istifade olunur.");
        }
        var newUser = new Domain.Enteties.User
        {
            Name = name,
            Surname = surname,
            Username = username,
            Password = PasswordHasher.HashPassword(password)
        };
        _unitOfWork.UserRepo.Add(newUser);
        _unitOfWork.SaveChanges();

    }

    public void LogIn(string username, string password)
    {
        var user = _unitOfWork.UserRepo.GetAll().FirstOrDefault(u => u.Username == username);
        if (user == null)
        {
            throw new Exception("Istifadeci tapilmadi.");
        }
        var hashedPassword = PasswordHasher.HashPassword(password);
        if (user.Password != hashedPassword)
        {
            throw new Exception("Sifre yanlishdir.");
        }


    }

    
}
