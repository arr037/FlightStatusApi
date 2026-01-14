using FlightStatusApi.Domain.Entities;
using FlightStatusApi.Domain.Interfaces;
using FlightStatusApi.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;

namespace FlightStatusApi.Infrastructure.Repositories;

public class FlightRepository : IFlightRepository
{
    private readonly ApplicationDbContext _context;

    public FlightRepository(ApplicationDbContext context)
    {
        _context = context;
    }

    public async Task<IEnumerable<Flight>> GetAllAsync(string? origin = null, string? destination = null)
    {
        var query = _context.Flights.AsQueryable();

        if (!string.IsNullOrWhiteSpace(origin))
        {
            query = query.Where(f => f.Origin.ToLower().Contains(origin.ToLower()));
        }

        if (!string.IsNullOrWhiteSpace(destination))
        {
            query = query.Where(f => f.Destination.ToLower().Contains(destination.ToLower()));
        }

        return await query.ToListAsync();
    }

    public async Task<Flight?> GetByIdAsync(int id)
    {
        return await _context.Flights.FindAsync(id);
    }

    public async Task<Flight> AddAsync(Flight flight)
    {
        _context.Flights.Add(flight);
        await _context.SaveChangesAsync();
        return flight;
    }

    public async Task UpdateAsync(Flight flight)
    {
        _context.Flights.Update(flight);
        await _context.SaveChangesAsync();
    }
}
