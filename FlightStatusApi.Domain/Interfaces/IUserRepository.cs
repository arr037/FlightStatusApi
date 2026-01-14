using FlightStatusApi.Domain.Entities;

namespace FlightStatusApi.Domain.Interfaces;

public interface IUserRepository
{
    Task<User?> GetByUsernameAsync(string username);
}
