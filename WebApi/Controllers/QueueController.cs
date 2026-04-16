using Domain.Modelse;
using Domain.Responce;
using Infrastructure.Interfaces;
using Microsoft.AspNetCore.Mvc;

namespace WebApi.Controllers;

[ApiController]
[Route("api/[controller]")]
public class QueueController(IQueueService queueService) : ControllerBase
{
    private readonly IQueueService _service = queueService;


    [HttpGet("appointments/{id}/events")]
    public Task<Responce<List<QueueEvent>>> GetEvents(int id)
       => _service.GetEventsByAppointmentIdAsync(id);
}
