using Domain.DTOs.RoomDto;
using Domain.Modelse;
using Domain.Responce;

namespace Infrastructure.Interfaces;

public interface IRoomService
{
    Task<Responce<Room>> CreateRoomAsync(CreateRoomDto dto);
    Task<Responce<List<Room>>> GetAllRoomAsync();
    Task<Responce<string>> UpdateRoomAsync(int id, UpdateRoomDto dto);
    Task<Responce<string>> DeactivateRoomAsync(int id);
}
