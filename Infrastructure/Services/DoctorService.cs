using System.Net;
using Dapper;
using Domain.DTOs.DoctorDto;
using Domain.Modelse;
using Domain.Responce;
using Infrastructure.Data;
using Infrastructure.Interfaces;
using Microsoft.Extensions.Logging;

namespace Infrastructure.Services;

public class DoctorService(ApplicationDbContext dbContext, ILogger<DoctorService> loggerService) : IDoctorService
{
    private readonly ApplicationDbContext _context = dbContext;
    private readonly ILogger<DoctorService> logger = loggerService;

    public async Task<Responce<Doctor>> CreateDoctorAsync(CreateDoctorDto dto)
    {
        using var conn = _context.Connection();

        var sql =
            @"insert into doctors(fullname, specialty, hiredate)
              values(@FullName, @Specialty, @HireDate)";

        var res = await conn.ExecuteAsync(sql, dto);
        if (res == 0)
        {
            logger.LogError("could not create new doctor");
            return new Responce<Doctor>(HttpStatusCode.InternalServerError, "Something went wrong!");
        }
        else
        {
            logger.LogInformation("New doctor created.");
            return new Responce<Doctor>(HttpStatusCode.OK, "Added successfully!");
        }
    }

    public async Task<Responce<string>> DeactivateDoctorAsync(int id)
    {
        using var con = _context.Connection();

        var rows = await con.ExecuteAsync(
            @"update doctors
              set isactive=false
              where id=@Id",
            new { id });

        if (rows == 0)
        {
            logger.LogWarning("Deactivate failed. Doctor {Id} not found", id);
            return new Responce<string>(HttpStatusCode.InternalServerError, "Not found");
        }

        logger.LogInformation("Doctor {Id} deactivated", id);

        return new Responce<string>(HttpStatusCode.OK, "Deactivated");
    }

    public async Task<Responce<List<Doctor>>> GetDoctorAllAsync()
    {
        using var conn = _context.Connection();
        var sql = "select * from doctors";

        var data = await conn.QueryAsync<Doctor>(sql);

        logger.LogInformation("Fetched all doctors");

        return new Responce<List<Doctor>>(HttpStatusCode.OK, "Success", data.ToList());

    }

    public async Task<Responce<Doctor>> GetDoctorByIdAsync(int id)
    {
        using var conn = _context.Connection();

        var sql = "select * from doctors where id = @Id";

        var user = await conn.QueryFirstOrDefaultAsync<Doctor>(sql, new { Id = id });


        if (user == null)
        {
            logger.LogWarning("Doctor with ID {Id} not found", id);
            return new Responce<Doctor>(HttpStatusCode.NotFound, "Not found");
        }

        logger.LogInformation("Fetched doctor {Id}", id);

        return new Responce<Doctor>(HttpStatusCode.OK, "Success", user);
    }

    public async Task<Responce<string>> UpdateDoctorAsync(int id, UpdateDoctorDto dto)
    {
        using var conn = _context.Connection();
        var sql = @"update doctors set fullname=@FullName,specialty=@Specialty,hiredate=@HireDate
                     where id = @Id";

        var res = await conn.ExecuteAsync(sql, new
        {
            dto.FullName,
            dto.Specialty,
            dto.HireDate

        });
        if (res == 0)
        {
            logger.LogWarning("Update failed. Doctor {Id} not found", id);
            return new Responce<string>(HttpStatusCode.NotFound, "Not found");
        }

        logger.LogInformation("Doctor {Id} updated", id);

        return new Responce<string>(HttpStatusCode.OK, "Updated");
    }
}