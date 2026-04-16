using System.Net;
using Dapper;
using Domain.DTOs.SlotDto;
using Domain.Modelse;
using Domain.Responce;
using Infrastructure.Data;
using Infrastructure.Interfaces;
using Microsoft.Extensions.Logging;

namespace Infrastructure.Services;

public class SlotService(ApplicationDbContext dbContext, ILogger<SlotService> loggerService) : ISlotService
{
    private readonly ApplicationDbContext _context = dbContext;
    private readonly ILogger<SlotService> _logger = loggerService;
    public async Task<Responce<ScheduleSlot>> CreateSlotAsync(CreateSlotDto dto)
    {
        try
        {
            if (dto.EndTime <= dto.StartTime)
                return new Responce<ScheduleSlot>(HttpStatusCode.BadRequest, "Invalid time");

            using var con = _context.Connection();

            var doctor = await con.ExecuteScalarAsync<bool>(
                "select isactive from doctors where id=@id",
                new { id = dto.DoctorId });

            var room = await con.ExecuteScalarAsync<bool>(
                "select isactive from rooms where id=@id",
                new { id = dto.RoomId });

            if (!doctor || !room)
                return new Responce<ScheduleSlot>(HttpStatusCode.BadRequest, "Doctor/Room inactive");

            var id = await con.ExecuteScalarAsync<int>(
                @"insert into schedule_slots(doctorid, roomid, starttime, endtime)
                  values(@DoctorId, @RoomId, @StartTime, @EndTime)", dto);

            var slot = new ScheduleSlot
            {
                Id = id,
                DoctorId = dto.DoctorId,
                RoomId = dto.RoomId,
                StartTime = dto.StartTime,
                EndTime = dto.EndTime,
                IsActive = true
            };

            _logger.LogInformation("Slot created {Id}", id);

            return new Responce<ScheduleSlot>(HttpStatusCode.OK, "Created", slot);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error creating slot");
            return new Responce<ScheduleSlot>(HttpStatusCode.InternalServerError, "Error");
        }
    }


    public async Task<Responce<string>> DeactivateSlotAsync(int id)
    {
        try
        {
            using var con = _context.Connection();

            var rows = await con.ExecuteAsync(
                @"update schedule_slots
                  set isactive=false
                  where id=@id",
                new { id });

            if (rows == 0)
            {
                _logger.LogWarning("Slot {Id} not found", id);
                return new Responce<string>(HttpStatusCode.NotFound, "Not found");
            }

            _logger.LogInformation("Slot {Id} deactivated", id);

            return new Responce<string>(HttpStatusCode.OK, "Deactivated");
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error deactivating slot {Id}", id);
            return new Responce<string>(HttpStatusCode.InternalServerError, "Error");
        }
    }

    public async Task<Responce<List<ScheduleSlot>>> GetAllSlotAsync()
    {
        using var conn = _context.Connection();
        var sql = @"select id,
                         doctorid as DoctorId,
                         roomid as RoomId,
                         starttime as StartTime,
                         endtime as EndTime,
                         isactive as IsActive
                  from schedule_slots";

        var data = await conn.QueryAsync<ScheduleSlot>(sql);

        _logger.LogInformation("Fetched all");

        return new Responce<List<ScheduleSlot>>(HttpStatusCode.OK, "Success", data.ToList());
    }

    public async Task<Responce<List<ScheduleSlot>>> GetByDoctorAsync(int doctorId)
    {
        try
        {
            using var con = _context.Connection();

            var data = (await con.QueryAsync<ScheduleSlot>(
                @"select id,
                         doctorid as DoctorId,
                         roomid as RoomId,
                         starttime as StartTime,
                         endtime as EndTime,
                         isactive as IsActive
                  from schedule_slots
                  where doctorid=@doctorId",
                new { doctorId })).ToList();

            return new Responce<List<ScheduleSlot>>(HttpStatusCode.OK, "Success", data);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error fetching doctor slots {DoctorId}", doctorId);
            return new Responce<List<ScheduleSlot>>(HttpStatusCode.InternalServerError, "Error");
        }
    }

    public async Task<Responce<ScheduleSlot>> GetSlotByIdAsync(int id)
    {
        try
        {
            using var con = _context.Connection();

            var data = await con.QueryFirstOrDefaultAsync<ScheduleSlot>(
                @"select id,
                         doctorid as DoctorId,
                         roomid as RoomId,
                         starttime as StartTime,
                         endtime as EndTime,
                         isactive as IsActive
                  from schedule_slots
                  where id=@id", new { id });

            if (data == null)
            {
                _logger.LogWarning("Slot {Id} not found", id);
                return new Responce<ScheduleSlot>(HttpStatusCode.NotFound, "Not found");
            }

            return new Responce<ScheduleSlot>(HttpStatusCode.OK, "Success", data);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error fetching slot {Id}", id);
            return new Responce<ScheduleSlot>(HttpStatusCode.InternalServerError, "Error");
        }
    }
}
