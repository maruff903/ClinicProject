using System.Net;
using Dapper;
using Domain.DTOs.RoomDto;
using Domain.Modelse;
using Domain.Responce;
using Infrastructure.Data;
using Infrastructure.Interfaces;
using Microsoft.Extensions.Logging;

namespace Infrastructure.Services;

public class RoomService(ApplicationDbContext dbContext, ILogger<RoomService> loggerService) : IRoomService
{
    private readonly ApplicationDbContext _context = dbContext;
    private readonly ILogger<RoomService> logger = loggerService;

    public async Task<Responce<Room>> CreateRoomAsync(CreateRoomDto dto)
    {
        using var conn = _context.Connection();

        var sql =
            @"insert into rooms(name)
              values(@Name)";

        var res = await conn.ExecuteAsync(sql, dto);
        if (res == 0)
        {
            logger.LogError("could not create new room");
            return new Responce<Room>(HttpStatusCode.InternalServerError, "Something went wrong!");
        }
        else
        {
            logger.LogInformation("New room created.");
            return new Responce<Room>(HttpStatusCode.OK, "Added successfully!");
        }
    }

    public async Task<Responce<string>> DeactivateRoomAsync(int id)
    {
        using var con = _context.Connection();

        var rows = await con.ExecuteAsync(
            @"update rooms
              set isactive=false
              where id=@Id",
            new { id });

        if (rows == 0)
        {
            logger.LogWarning("Deactivate failed. Room {Id} not found", id);
            return new Responce<string>(HttpStatusCode.InternalServerError, "Not found");
        }

        logger.LogInformation("Room {Id} deactivated", id);

        return new Responce<string>(HttpStatusCode.OK, "Deactivated");
    }

    public async Task<Responce<List<Room>>> GetAllRoomAsync()
    {
        using var conn = _context.Connection();
        var sql = "select * from rooms";

        var data = await conn.QueryAsync<Room>(sql);

        logger.LogInformation("Fetched all rooms");

        return new Responce<List<Room>>(HttpStatusCode.OK, "Success", data.ToList());
    }

    public async Task<Responce<string>> UpdateRoomAsync(int id, UpdateRoomDto dto)
    {
        using var conn = _context.Connection();
        var sql = @"update rooms set name=@Name
                     where id = @Id";

        var res = await conn.ExecuteAsync(sql, new
        {
            dto.Name,

        });
        if (res == 0)
        {
            logger.LogWarning("Update failed. Room {Id} not found", id);
            return new Responce<string>(HttpStatusCode.NotFound, "Not found");
        }

        logger.LogInformation("Room {Id} updated", id);

        return new Responce<string>(HttpStatusCode.OK, "Updated");
    }

}
