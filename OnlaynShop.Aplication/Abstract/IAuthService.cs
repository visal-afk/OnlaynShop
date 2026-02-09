namespace OnlaynShop.Aplication.Abstract;

public interface IAuthService
{
    void SignUp(string name,string surname,string username, string password);
    void LogIn(string username, string password);
    
}
