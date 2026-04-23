using MyCrudApp.Models;
public interface IUserServices
{
    Task<List<Users>> GetAllUsers();

    Task<Users?> GetUserById(int id);
}