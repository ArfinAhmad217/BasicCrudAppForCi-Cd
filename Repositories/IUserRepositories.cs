using MyCrudApp.Models;

public interface IUserRepositories
{
    Task<List<Users>> GetAllUsers();
    Task<Users?> GetUserById(int id);
}