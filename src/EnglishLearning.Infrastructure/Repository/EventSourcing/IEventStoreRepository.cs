using EnglishLearning.Core.Events;

namespace EnglishLearning.Infrastructure.Repository.EventSourcing;

public interface IEventStoreRepository : IDisposable
{
    void Store(StoredEvent theEvent);
    Task<IList<StoredEvent>> All(Guid aggregateId);
}
