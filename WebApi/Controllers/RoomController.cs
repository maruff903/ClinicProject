using Domain.DTOs.RoomDto;
using Domain.Modelse;
using Domain.Responce;
using Infrastructure.Interfaces;
using Microsoft.AspNetCore.Mvc;

namespace WebApi.Controllers;

[ApiController]
[Route("api/[controller]")]
public class RoomController(IRoomService roomService) : ControllerBase
{
     private readonly IRoomService service = roomService;

    [HttpPost]
    public async Task<Responce<Room>> CreateAsync(CreateRoomDto dto)
    {
        return await service.CreateRoomAsync(dto);
    }

    [HttpGet]
    public async Task<Responce<List<Room>>> GetAll()
    {

        return await service.GetAllRoomAsync();
    }


    [HttpPut("{id}")]
    public async Task<Responce<string>> Update(int id, UpdateRoomDto dto)
    {
        return await service.UpdateRoomAsync(id, dto);

    }

    [HttpPatch("{id}/deactivate")]
    public async Task<Responce<string>> Deactivate(int id)
    {
        return await service.DeactivateRoomAsync(id);

    }
}
