using MassTransit;
using Microsoft.Extensions.Logging;
using Newtonsoft.Json;
using Event = EnglishLearning.Core.Messaging.Event;

namespace EnglishLearning.Infrastructure;

public class EventConsumer : IConsumer<Event>
{
    private readonly ILogger<EventConsumer> _logger;

    public EventConsumer(ILogger<EventConsumer> logger)
    {
        _logger = logger;
    }

    public Task Consume(ConsumeContext<Event> context)
    {

        _logger.LogInformation("EventConsumer:" + JsonConvert.SerializeObject(context.Message));
        return Task.CompletedTask;
    }
}
