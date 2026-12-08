using System.Data;

namespace EnglishLearning.Core.Data;

public interface ISqlConnectionFactory
{
    IDbConnection GetOpenConnection();
}
