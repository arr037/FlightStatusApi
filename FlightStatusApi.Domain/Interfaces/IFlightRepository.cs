using FlightStatusApi.Domain.Entities;

namespace FlightStatusApi.Domain.Interfaces;

public interface IFlightRepository
{
    Task<IEnumerable<Flight>> GetAllAsync(string? origin = null, string? destination = null);
    Task<Flight?> GetByIdAsync(int id);
    Task<Flight> AddAsync(Flight flight);
    Task UpdateAsync(Flight flight);
}
