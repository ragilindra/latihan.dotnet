using Dapper;

namespace LatihanDotnet.DataAccess;

public class QueryDataAccess
{
    private readonly DbConnectionFactory _connectionFactory;

    public QueryDataAccess(DbConnectionFactory connectionFactory)
    {
        _connectionFactory = connectionFactory;
    }

    public async Task<IEnumerable<dynamic>> ExecuteQueryAsync(string query)
    {
        using var connection = _connectionFactory.CreateConnection();
        return await connection.QueryAsync(query);
    }
}
