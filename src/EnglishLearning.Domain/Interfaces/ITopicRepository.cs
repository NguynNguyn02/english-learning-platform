using EnglishLearning.Domain.Models;
using EnglishLearning.Core.Data;

namespace EnglishLearning.Domain.Interfaces;

public interface ITopicRepository : IRepository<Topic>
{
    Task<bool> NameIsExist(string name, Guid? excludeId = null);
}
