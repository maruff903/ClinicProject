using Domain.DTOs.PatientDto;
using Domain.Modelse;
using Domain.Responce;
using Infrastructure.Interfaces;
using Microsoft.AspNetCore.Mvc;

namespace WebApi.Controllers;

[ApiController]
[Route("api/[controller]")]
public class PatientController(IPatientService patientService) : ControllerBase
{
    private readonly IPatientService service = patientService;

    [HttpPost]
    public async Task<Responce<Patient>> CreateAsync(PatientCreateDto dto)
    {
        return await service.CreatePatientAsync(dto);
    }

    [HttpGet]
    public async Task<Responce<List<Patient>>> GetAll()
    {

        return await service.GetPatientAllAsync();
    }

    [HttpGet("{id}")]
    public async Task<Responce<Patient>> GetById(int id)
    {
        return await service.GetPatientByIdAsync(id);

    }

    [HttpPut("{id}")]
    public async Task<Responce<string>> Update(int id, PatientUpdateDto dto)
    {
        return await service.UpdatePatientAsync(id, dto);

    }

    [HttpPatch("{id}/deactivate")]
    public async Task<Responce<string>> Deactivate(int id)
    {
        return await service.DeactivateAsync(id);

    }
}
