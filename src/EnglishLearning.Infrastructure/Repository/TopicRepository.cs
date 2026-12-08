using Microsoft.EntityFrameworkCore;
using EnglishLearning.Domain.Interfaces;
using EnglishLearning.Domain.Models;
using EnglishLearning.Infrastructure.Context;

namespace EnglishLearning.Infrastructure.Repository;

internal class TopicRepository : BaseRepository<Topic>, ITopicRepository
{
    public TopicRepository(AppDbContext context) : base(context)
    {
    }

    public async Task<bool> NameIsExist(string name, Guid? excludeId = null)
    {
        return await _dbSet
            .AsQueryable()
            .AnyAsync(x => x.Name == name && (excludeId == null || x.Id != excludeId));
    }
}
