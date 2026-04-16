using System.Net;
using Dapper;
using Domain.DTOs.PatientDto;
using Domain.Modelse;
using Domain.Responce;
using Infrastructure.Data;
using Infrastructure.Interfaces;
using Microsoft.Extensions.Logging;

namespace Infrastructure.Services;

public class PatientService(ApplicationDbContext dbContext, ILogger<PatientService> loggerService) : IPatientService
{
    private readonly ApplicationDbContext _context = dbContext;
    private readonly ILogger<PatientService> logger = loggerService;
    public async Task<Responce<Patient>> CreatePatientAsync(PatientCreateDto dto)
    {

        using var conn = _context.Connection();

        var sql =
            @"insert into patients(fullname, phone, birthdate)
              values(@FullName, @Phone, @BirthDate)";

        var res = await conn.ExecuteAsync(sql, dto);
        if (res == 0)
        {
            logger.LogError("could not create new patient");
            return new Responce<Patient>(HttpStatusCode.InternalServerError, "Something went wrong!");
        }
        else
        {
            logger.LogInformation("New patient created.");
            return new Responce<Patient>(HttpStatusCode.OK, "Added successfully!");
        }
    }

    public async Task<Responce<string>> DeactivateAsync(int id)
    {
        using var con = _context.Connection();

        var rows = await con.ExecuteAsync(
            @"update patients
              set isactive=false
              where id=@Id",
            new { id });

        if (rows == 0)
        {
            logger.LogWarning("Deactivate failed. Patient {Id} not found", id);
            return new Responce<string>(HttpStatusCode.InternalServerError, "Not found");
        }

        logger.LogInformation("Patient {Id} deactivated", id);

        return new Responce<string>(HttpStatusCode.OK, "Deactivated");
    }

    public async Task<Responce<List<Patient>>> GetPatientAllAsync()
    {
        using var conn = _context.Connection();
        var sql = "select * from patients";

        var data = await conn.QueryAsync<Patient>(sql);

        logger.LogInformation("Fetched all patients");

        return new Responce<List<Patient>>(HttpStatusCode.OK, "Success", data.ToList());

    }

    public async Task<Responce<Patient>> GetPatientByIdAsync(int id)
    {
        using var conn = _context.Connection();

        var sql = "select * from patients where id = @Id";

        var user = await conn.QueryFirstOrDefaultAsync<Patient>(sql, new { Id = id });


        if (user == null)
        {
            logger.LogWarning("Patient with ID {Id} not found", id);
            return new Responce<Patient>(HttpStatusCode.NotFound, "Not found");
        }

        logger.LogInformation("Fetched patient {Id}", id);

        return new Responce<Patient>(HttpStatusCode.OK, "Success", user);
    }

    public async Task<Responce<string>> UpdatePatientAsync(int id, PatientUpdateDto dto)
    {
        using var conn = _context.Connection();
        var sql = @"update patients set fullname=@FullName,phone=@Phone,birthdate=@BirthDate
                     where id = @Id";

        var res = await conn.ExecuteAsync(sql, new
        {
            dto.FullName,
            dto.Phone,
            dto.BirthDate

        });
        if (res == 0)
        {
            logger.LogWarning("Update failed. Patient {Id} not found", id);
            return new Responce<string>(HttpStatusCode.NotFound, "Not found");
        }

        logger.LogInformation("Patient {Id} updated", id);

        return new Responce<string>(HttpStatusCode.OK, "Updated");
    }

}


