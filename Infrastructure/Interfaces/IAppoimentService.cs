using Domain.DTOs.AppoimentDto;
using Domain.Modelse;
using Domain.Responce;

namespace Infrastructure.Interfaces;

public interface IAppointmentService
{
    Task<Responce<Appointment>> CreateAppointmentAsync(CreateAppointmentDto dto);
    Task<Responce<List<Appointment>>> GetAllAppointmentAsync();
    Task<Responce<Appointment>> GetAppointmentByIdAsync(int id);
    Task<Responce<List<Appointment>>> GetByDoctorAsync(int doctorId);

    Task<Responce<string>> CheckInAsync(int id);
    Task<Responce<string>> StartAsync(int id);
    Task<Responce<string>> FinishAsync(int id);
    Task<Responce<string>> CancelAsync(int id);
}
