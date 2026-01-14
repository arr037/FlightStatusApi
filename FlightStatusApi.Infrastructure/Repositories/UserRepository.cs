using FlightStatusApi.Domain.Entities;
using FlightStatusApi.Domain.Interfaces;
using FlightStatusApi.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;

namespace FlightStatusApi.Infrastructure.Repositories;

public class UserRepository : IUserRepository
{
    private readonly ApplicationDbContext _context;

    public UserRepository(ApplicationDbContext context)
    {
        _context = context;
    }

    public async Task<User?> GetByUsernameAsync(string username)
    {
        return await _context.Users
            .Include(u => u.Role)
            .FirstOrDefaultAsync(u => u.Username == username);
    }
}
