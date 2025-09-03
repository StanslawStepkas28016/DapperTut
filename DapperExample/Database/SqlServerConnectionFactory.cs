using System.Data;
using Microsoft.Data.SqlClient;

namespace DapperTut.Database;

public class SqlServerConnectionFactory : ISqlServerConnectionFactory
{
    private readonly string _connectionString;

    public SqlServerConnectionFactory(string connectionString)
    {
        _connectionString = connectionString;
    }

    public async Task<IDbConnection> CreateConnectionAsync(CancellationToken cancellationToken)
    {
        var sqlConnection = new SqlConnection(_connectionString);
        await sqlConnection.OpenAsync(cancellationToken);
        return sqlConnection;
    }
}