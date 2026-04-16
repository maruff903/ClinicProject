using Domain.DTOs.DoctorDto;
using Domain.Modelse;
using Domain.Responce;

namespace Infrastructure.Interfaces;

public interface IDoctorService
{
    Task<Responce<Doctor>> CreateDoctorAsync(CreateDoctorDto dto);
    Task<Responce<List<Doctor>>> GetDoctorAllAsync();
    Task<Responce<Doctor>> GetDoctorByIdAsync(int id);
    Task<Responce<string>> UpdateDoctorAsync(int id, UpdateDoctorDto dto);
    Task<Responce<string>> DeactivateDoctorAsync(int id);
}
