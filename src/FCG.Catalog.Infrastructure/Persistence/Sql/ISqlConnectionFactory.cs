using System.Data;

namespace FCG.Catalog.Infrastructure.Persistence.Sql;

public interface ISqlConnectionFactory
{
    IDbConnection CreateConnection();
}
