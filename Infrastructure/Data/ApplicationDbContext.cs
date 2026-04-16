using System.Data;
using Npgsql;

namespace Infrastructure.Data;

public class ApplicationDbContext
{
    private readonly string _connectionString = "Host=localhost;Port=5432;Username=postgres;Database=Clinic;Password=maruf500507205";

    public NpgsqlConnection Connection()
        => new NpgsqlConnection(_connectionString);
}
