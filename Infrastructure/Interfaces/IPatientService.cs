using Domain.DTOs.PatientDto;
using Domain.Modelse;
using Domain.Responce;

namespace Infrastructure.Interfaces;

public interface IPatientService
{
    Task<Responce<Patient>> CreatePatientAsync(PatientCreateDto dto);
    Task<Responce<List<Patient>>> GetPatientAllAsync();
    Task<Responce<Patient>> GetPatientByIdAsync(int id);
    Task<Responce<string>> UpdatePatientAsync(int id, PatientUpdateDto dto);
    Task<Responce<string>> DeactivateAsync(int id);
}
