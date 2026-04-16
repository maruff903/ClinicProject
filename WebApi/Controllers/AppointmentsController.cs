using Domain.DTOs.AppoimentDto;
using Domain.Modelse;
using Domain.Responce;
using Infrastructure.Interfaces;
using Microsoft.AspNetCore.Mvc;

namespace WebApi.Controllers;

[ApiController]
[Route("api/[controller]")]

public class AppointmentsController(IAppointmentService appointmentService) : ControllerBase
{
    private readonly IAppointmentService _service = appointmentService;

   
    [HttpPost("/appointments")]
    public Task<Responce<Appointment>> Create([FromBody] CreateAppointmentDto dto)
        => _service.CreateAppointmentAsync(dto);

   
    [HttpGet("/appointments")]
    public Task<Responce<List<Appointment>>> GetAll()
        => _service.GetAllAppointmentAsync();

    
    [HttpGet("/appointments/{id}")]
    public Task<Responce<Appointment>> GetById(int id)
        => _service.GetAppointmentByIdAsync(id);


    [HttpGet("/appointments/doctor/{doctorId}")]
    public Task<Responce<List<Appointment>>> GetByDoctor(int doctorId)
        => _service.GetByDoctorAsync(doctorId);

    [HttpPatch("/appointments/{id}/checkin")]
    public Task<Responce<string>> CheckIn(int id)
        => _service.CheckInAsync(id);

 
    [HttpPatch("/appointments/{id}/start")]
    public Task<Responce<string>> Start(int id)
        => _service.StartAsync(id);


    [HttpPatch("/appointments/{id}/finish")]
    public Task<Responce<string>> Finish(int id)
        => _service.FinishAsync(id);

    [HttpPatch("/appointments/{id}/cancel")]
    public Task<Responce<string>> Cancel(int id)
        => _service.CancelAsync(id);
}