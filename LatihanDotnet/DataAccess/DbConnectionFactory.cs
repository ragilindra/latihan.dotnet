using Npgsql;
using System.Data;

namespace LatihanDotnet.DataAccess;

public class DbConnectionFactory
{
    private readonly string _connectionString;

    public DbConnectionFactory(IConfiguration configuration)
    {
        _connectionString = configuration.GetConnectionString("PostgreSQL")
            ?? throw new InvalidOperationException("PostgreSQL connection string not found");
    }

    public IDbConnection CreateConnection() => new NpgsqlConnection(_connectionString);
}
