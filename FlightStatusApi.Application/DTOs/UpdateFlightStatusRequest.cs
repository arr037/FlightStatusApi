using FlightStatusApi.Domain.Enums;

namespace FlightStatusApi.Application.DTOs;

public class UpdateFlightStatusRequest
{
    public FlightStatus Status { get; set; }
}
