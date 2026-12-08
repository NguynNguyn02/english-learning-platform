using System.Threading.Tasks;

namespace EnglishLearning.Core.Data;

public interface IUnitOfWork
{
    Task<bool> Commit();
}
