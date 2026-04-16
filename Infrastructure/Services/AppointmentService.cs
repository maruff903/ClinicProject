using System.Net;
using Dapper;
using Domain.DTOs.AppoimentDto;
using Domain.Modelse;
using Domain.Responce;
using Infrastructure.Data;
using Infrastructure.Interfaces;
using Microsoft.Extensions.Logging;

namespace Infrastructure.Services;

public class AppointmentService(ApplicationDbContext dbContext, ILogger<AppointmentService> loggerService) : IAppointmentService
{
    private readonly ApplicationDbContext _context = dbContext;
    private readonly ILogger<AppointmentService> _logger = loggerService;



    public async Task<Responce<Appointment>> CreateAppointmentAsync(CreateAppointmentDto dto)
    {
        using var conn = _context.Connection();
        conn.Open();
        using var tr = conn.BeginTransaction();

        try
        {

            var patient = await conn.ExecuteScalarAsync<bool>(
                "select isactive from patients where id=@id",
                new { id = dto.PatientId }, tr);

            if (!patient)
                return new Responce<Appointment>(HttpStatusCode.BadRequest, "Patient inactive");


            var slot = await conn.QueryFirstOrDefaultAsync(
                @"select s.id, d.isactive doctor, r.isactive room
                  from schedule_slots s
                  join doctors d on d.id = s.doctorid
                  join rooms r on r.id = s.roomid
                  where s.id=@id",
                new { id = dto.SlotId }, tr);

            if (slot == null || !slot.doctor || !slot.room)
                return new Responce<Appointment>(HttpStatusCode.BadRequest, "Invalid slot");


            var busy = await conn.ExecuteScalarAsync<bool>(
                @"select exists(
                    select 1 from appointments
                    where slotid=@slotId and status<>5
                )",
                new { slotId = dto.SlotId }, tr);

            if (busy)
                return new Responce<Appointment>(HttpStatusCode.BadRequest, "Slot already booked");


            var id = await conn.ExecuteScalarAsync<int>(
                @"insert into appointments(patientid, slotid)
                  values(@PatientId, @SlotId)
                  returning id",
                dto, tr);


            await conn.ExecuteAsync(
                @"insert into queue_events(appointmentid, eventtype)
                  values(@id,1)",
                new { id }, tr);

            tr.Commit();

            var result = new Appointment
            {
                Id = id,
                PatientId = dto.PatientId,
                SlotId = dto.SlotId,
                Status = 1
            };

            _logger.LogInformation("Appointment created {Id}", id);

            return new Responce<Appointment>(HttpStatusCode.OK, "Created", result);
        }
        catch (Exception ex)
        {
            tr.Rollback();
            _logger.LogError(ex, "CreateAppointment error");
            return new Responce<Appointment>(HttpStatusCode.InternalServerError, "Error");
        }
    }


    public async Task<Responce<List<Appointment>>> GetAllAppointmentAsync()
    {
        using var conn = _context.Connection();

        var data = (await conn.QueryAsync<Appointment>(
            @"select id,
                     patientid as PatientId,
                     slotid as SlotId,
                     status
              from appointments")).ToList();

        return new Responce<List<Appointment>>(HttpStatusCode.OK, "Success", data);
    }


    public async Task<Responce<Appointment>> GetAppointmentByIdAsync(int id)
    {
        using var conn = _context.Connection();

        var data = await conn.QueryFirstOrDefaultAsync<Appointment>(
            @"select id,
                     patientid as PatientId,
                     slotid as SlotId,
                     status
              from appointments
              where id=@id",
            new { id });

        if (data == null)
            return new Responce<Appointment>(HttpStatusCode.NotFound, "Not found");

        return new Responce<Appointment>(HttpStatusCode.OK, "Success", data);
    }


    public async Task<Responce<List<Appointment>>> GetByDoctorAsync(int doctorId)
    {
        using var conn = _context.Connection();

        var data = (await conn.QueryAsync<Appointment>(
            @"select a.id,
                     a.patientid as PatientId,
                     a.slotid as SlotId,
                     a.status
              from appointments a
              join schedule_slots s on s.id = a.slotid
              where s.doctorid=@doctorId",
            new { doctorId })).ToList();

        return new Responce<List<Appointment>>(HttpStatusCode.OK, "Success", data);
    }



    public Task<Responce<string>> CheckInAsync(int id)
        => ChangeStatus(id, 2);

    public Task<Responce<string>> StartAsync(int id)
        => ChangeStatus(id, 3);

    public Task<Responce<string>> FinishAsync(int id)
        => ChangeStatus(id, 4);

    public Task<Responce<string>> CancelAsync(int id)
        => ChangeStatus(id, 5);


    private async Task<Responce<string>> ChangeStatus(int id, int newStatus)
    {
        using var conn = _context.Connection();
        conn.Open();
        using var tr = conn.BeginTransaction();

        try
        {
            var current = await conn.ExecuteScalarAsync<int>(
                "select status from appointments where id=@id",
                new { id }, tr);

            if (!IsValid(current, newStatus))
                return new Responce<string>(HttpStatusCode.BadRequest, "Invalid status transition");

            await conn.ExecuteAsync(
                @"update appointments
                  set status=@newStatus, updatedat=now()
                  where id=@id",
                new { id, newStatus }, tr);

            await conn.ExecuteAsync(
                @"insert into queue_events(appointmentid, eventtype)
                  values(@id,@newStatus)",
                new { id, newStatus }, tr);

            tr.Commit();

            _logger.LogInformation("Appointment {Id} status changed to {Status}", id, newStatus);

            return new Responce<string>(HttpStatusCode.OK, "Updated");
        }
        catch (Exception ex)
        {
            tr.Rollback();
            _logger.LogError(ex, "Status change error");
            return new Responce<string>(HttpStatusCode.InternalServerError, "Error");
        }
    }


    private bool IsValid(int current, int next)
    {
        return (current, next) switch
        {
            (1, 2) => true,
            (2, 3) => true,
            (3, 4) => true,

            (1, 5) => true,
            (2, 5) => true,
            (3, 5) => true,

            _ => false
        };
    }
}