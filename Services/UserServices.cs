using MyCrudApp.Models;
using MyCrudApp.Repositories;
using MyCrudApp.Data;

namespace MyCrudApp.Services;
public class UserServices : IUserServices
{
    private readonly IUserRepositories _repository;
    

    public UserServices(IUserRepositories repository)
    {
        _repository = repository;
    }

        public async Task<List<Users>> GetAllUsers()
        {
            var result = await _repository.GetAllUsers();
            return result;
        }

        public async Task<Users?> GetUserById(int id)
        {
            var result = await _repository.GetUserById(id);
            return result;
        }

}