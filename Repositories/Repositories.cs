using Microsoft.EntityFrameworkCore;
using MyCrudApp.Models;
using MyCrudApp.Data;

namespace MyCrudApp.Repositories;
public class UserRepositories : IUserRepositories
{
    private readonly AppDbContext _context;
   
    public UserRepositories( AppDbContext context)
    {
        _context = context;
        
    }

    public async Task<List<Users>> GetAllUsers()
    {
        var result = await _context.Users.ToListAsync();
        return result;
    }

    public async Task<Users?> GetUserById(int id)
    {
        var result = await _context.Users.FindAsync(id);
        return result;
    }
}

