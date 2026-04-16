using System.Net;
using Dapper;
using Domain.Modelse;
using Domain.Responce;
using Infrastructure.Data;
using Infrastructure.Interfaces;
using Microsoft.Extensions.Logging;

namespace Infrastructure.Services;


public class QueueService(ApplicationDbContext dbContext, ILogger<QueueService> loggerService) : IQueueService
{
    private readonly ApplicationDbContext _context = dbContext;
    private readonly ILogger<QueueService> _logger = loggerService;
    public async Task<Responce<List<QueueEvent>>> GetEventsByAppointmentIdAsync(int appointmentId)
    {
        try
        {
            using var conn = _context.Connection();

            var data = (await conn.QueryAsync<QueueEvent>(
                @"select id,
                         appointmentid as AppointmentId,
                         eventtype as EventType,
                         createdat as CreatedAt
                  from queue_events
                  where appointmentid=@appointmentId
                  order by createdat asc",
                new { appointmentId })).ToList();

            _logger.LogInformation("Fetched events for appointment {Id}", appointmentId);

            return new Responce<List<QueueEvent>>(HttpStatusCode.OK, "Success", data);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error fetching queue events");
            return new Responce<List<QueueEvent>>(HttpStatusCode.InternalServerError, "Error");
        }
    }
}

