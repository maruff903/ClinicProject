using Domain.DTOs.DoctorDto;
using Domain.Modelse;
using Domain.Responce;
using Infrastructure.Interfaces;
using Microsoft.AspNetCore.Mvc;

namespace WebApi.Controllers;

[ApiController]
[Route("api/[controller]")]
public class DoctorController(IDoctorService doctorService) : ControllerBase
{
    private readonly IDoctorService service = doctorService;

    [HttpPost]
    public async Task<Responce<Doctor>> CreateAsync(CreateDoctorDto dto)
    {
        return await service.CreateDoctorAsync(dto);
    }

    [HttpGet]
    public async Task<Responce<List<Doctor>>> GetAll()
    {

        return await service.GetDoctorAllAsync();
    }

    [HttpGet("{id}")]
    public async Task<Responce<Doctor>> GetById(int id)
    {
        return await service.GetDoctorByIdAsync(id);

    }

    [HttpPut("{id}")]
    public async Task<Responce<string>> Update(int id, UpdateDoctorDto dto)
    {
        return await service.UpdateDoctorAsync(id, dto);

    }

    [HttpPatch("{id}/deactivate")]
    public async Task<Responce<string>> Deactivate(int id)
    {
        return await service.DeactivateDoctorAsync(id);

    }
}
