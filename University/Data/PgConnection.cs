using Npgsql;
using System.Data;

namespace University.Data;

public class PgConnection
{
    private readonly string _connectionString;

    public PgConnection(IConfiguration configuration)
    {
        _connectionString = configuration.GetConnectionString("DefaultConnection")
                            ?? throw new InvalidOperationException("Connection string 'DefaultConnection' not found.");
    }

    public IDbConnection CreateConnection() => new NpgsqlConnection(_connectionString);
}