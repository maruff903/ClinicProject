using Domain.DTOs.SlotDto;
using Domain.Modelse;
using Domain.Responce;
using Infrastructure.Interfaces;
using Microsoft.AspNetCore.Mvc;

namespace WebApi.Controllers;

[ApiController]
[Route("api/[controller]")]
public class ScheduleSlotsController(ISlotService slotService) : ControllerBase
{
    private readonly ISlotService _service = slotService;

    [HttpPost("/slots")]
    public Task<Responce<ScheduleSlot>> Create(CreateSlotDto dto)
       => _service.CreateSlotAsync(dto);


    [HttpGet("/slots")]
    public Task<Responce<List<ScheduleSlot>>> GetAll()
        => _service.GetAllSlotAsync();


    [HttpGet("/slots/{id}")]
    public Task<Responce<ScheduleSlot>> GetById(int id)
        => _service.GetSlotByIdAsync(id);


    [HttpGet("/slots/doctor/{doctorId}")]
    public Task<Responce<List<ScheduleSlot>>> GetByDoctor(int doctorId)
        => _service.GetByDoctorAsync(doctorId);


    [HttpPatch("/slots/{id}/deactivate")]
    public Task<Responce<string>> Deactivate(int id)
        => _service.DeactivateSlotAsync(id);
}
