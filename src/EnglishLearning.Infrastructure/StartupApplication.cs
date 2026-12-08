using EnglishLearning.Infrastructure.RedisCache.Configs;
using Flurl.Http.Configuration;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Hosting;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using StackExchange.Redis;
using EnglishLearning.Domain.Interfaces;
using EnglishLearning.Infrastructure.Consul;
using EnglishLearning.Infrastructure.Context;
using EnglishLearning.Infrastructure.EventSourcing;
using EnglishLearning.Infrastructure.FileConfig;
using EnglishLearning.Infrastructure.MassTransit;
using EnglishLearning.Infrastructure.Repository;
using EnglishLearning.Infrastructure.Repository.EventSourcing;
using EnglishLearning.Core;
using EnglishLearning.Core.Events;
using EnglishLearning.Core.Mediator;

namespace EnglishLearning.Infrastructure;

public class StartupApplication : IStartupApplication
{
    public int Priority => 2;
    public bool BeforeConfigure => true;

    public void ConfigureServices(IServiceCollection services, IConfiguration configuration)
    {
        services.AddHttpClient();

        // Consul service discovery: chỉ bật khi có ConsulOptions:ConsulAddress
        if (IsConsulEnabled(configuration))
            services.AddConsul(configuration);

        // Database chính
        var connectionString = configuration.GetConnectionString("DefaultConnection");
        services.AddDbContext<AppDbContext>(options => options.UseSqlServer(connectionString));

        // Database lưu event (event sourcing)
        var eventConnectionString = configuration.GetConnectionString("EventStoreConnection");
        services.AddDbContext<EventStoreSqlContext>(options => options.UseSqlServer(eventConnectionString));

        services.AddScoped<Publisher>();
        services.AddScoped<IMediatorHandler, EnglishLearning.Infrastructure.Bus.MediatorHandler>();
        services.AddScoped<IEventStoreRepository, EventStoreSqlRepository>();
        services.AddScoped<IEventStore, SqlEventStore>();

        // Repositories - đăng ký repository mới ở đây
        services.AddScoped<ITopicRepository, TopicRepository>();

        // RabbitMQ / MassTransit (bật bằng RabbitConfig:RabbitEnabled)
        services.AddRabbitMQ(configuration);

        services.AddSingleton<IFlurlClientFactory, PerBaseUrlFlurlClientFactory>();

        // Redis
        var redisConfig = configuration.GetSection("Redis").Get<RedisConfig>();
        if (redisConfig is not null && !string.IsNullOrWhiteSpace(redisConfig.Server))
        {
            var redisConnectConfig = new ConfigurationOptions
            {
                EndPoints = { redisConfig.Server },
                Password = redisConfig.Password,
                DefaultDatabase = redisConfig.DbId,
                AbortOnConnectFail = false,
            };
            services.AddSingleton<IConnectionMultiplexer>(_ => ConnectionMultiplexer.Connect(redisConnectConfig));
            services.AddStackExchangeRedisCache(options => options.ConfigurationOptions = redisConnectConfig);
        }
        else
        {
            services.AddDistributedMemoryCache();
        }

        services.Configure<FileUploadConfig>(configuration.GetSection("FileUpload"));
    }

    public void Configure(WebApplication application, IWebHostEnvironment webHostEnvironment)
    {
        if (IsConsulEnabled(application.Configuration))
            application.UseConsul(application.Lifetime);
    }

    private static bool IsConsulEnabled(IConfiguration configuration)
        => !string.IsNullOrWhiteSpace(configuration["ConsulOptions:ConsulAddress"]);
}
