using FlightStatusApi.Application.Common.Interfaces;
using FlightStatusApi.Domain.Entities;
using FlightStatusApi.Domain.Enums;

namespace FlightStatusApi.Infrastructure.Data;

public static class DataSeeder
{
    public static void SeedData(ApplicationDbContext context, IPasswordHasher passwordHasher)
    {
        if (!context.Roles.Any())
        {
            var roles = new List<Role>
            {
                new Role { Code = "User" },
                new Role { Code = "Moderator" }
            };

            context.Roles.AddRange(roles);
            context.SaveChanges();
        }

        if (!context.Users.Any())
        {
            var userRole = context.Roles.First(r => r.Code == "User");
            var moderatorRole = context.Roles.First(r => r.Code == "Moderator");

            var users = new List<User>
            {
                new User
                {
                    Username = "user",
                    Password = passwordHasher.Hash("user123"),
                    RoleId = userRole.Id
                },
                new User
                {
                    Username = "moderator",
                    Password = passwordHasher.Hash("mod123"),
                    RoleId = moderatorRole.Id
                }
            };

            context.Users.AddRange(users);
            context.SaveChanges();
        }

        if (!context.Flights.Any())
        {
            var flights = new List<Flight>
            {
                new Flight
                {
                    Origin = "Almaty",
                    Destination = "Astana",
                    Departure = DateTimeOffset.UtcNow.AddHours(2),
                    Arrival = DateTimeOffset.UtcNow.AddHours(4),
                    Status = FlightStatus.InTime
                },
                new Flight
                {
                    Origin = "Astana",
                    Destination = "London",
                    Departure = DateTimeOffset.UtcNow.AddHours(5),
                    Arrival = DateTimeOffset.UtcNow.AddHours(12),
                    Status = FlightStatus.InTime
                },
                new Flight
                {
                    Origin = "Almaty",
                    Destination = "Dubai",
                    Departure = DateTimeOffset.UtcNow.AddHours(3),
                    Arrival = DateTimeOffset.UtcNow.AddHours(7),
                    Status = FlightStatus.Delayed
                },
                new Flight
                {
                    Origin = "Moscow",
                    Destination = "Almaty",
                    Departure = DateTimeOffset.UtcNow.AddHours(6),
                    Arrival = DateTimeOffset.UtcNow.AddHours(10),
                    Status = FlightStatus.Cancelled
                }
            };

            context.Flights.AddRange(flights);
            context.SaveChanges();
        }
    }
}
