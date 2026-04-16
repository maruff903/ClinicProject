using Domain.Modelse;
using Domain.Responce;

namespace Infrastructure.Interfaces;

public interface IQueueService
{
     Task<Responce<List<QueueEvent>>> GetEventsByAppointmentIdAsync(int appointmentId);
}
