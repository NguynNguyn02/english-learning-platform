using EnglishLearning.Core.Messaging;

namespace EnglishLearning.Core.Events;

public interface IEventStore
{
    void Save<T>(T theEvent) where T : Event;
}
