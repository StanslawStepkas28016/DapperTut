using System.Data;

namespace DapperTut.Database;

public interface ISqlServerConnectionFactory
{
    Task<IDbConnection> CreateConnectionAsync(CancellationToken cancellationToken);
}