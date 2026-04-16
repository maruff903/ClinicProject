using Domain.DTOs.SlotDto;
using Domain.Modelse;
using Domain.Responce;

namespace Infrastructure.Interfaces;

public interface ISlotService
{
    Task<Responce<ScheduleSlot>> CreateSlotAsync(CreateSlotDto dto);
    Task<Responce<List<ScheduleSlot>>> GetAllSlotAsync();
    Task<Responce<ScheduleSlot>> GetSlotByIdAsync(int id);
    Task<Responce<List<ScheduleSlot>>> GetByDoctorAsync(int doctorId);
    Task<Responce<string>> DeactivateSlotAsync(int id);
}
