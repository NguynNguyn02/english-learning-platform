using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using StackExchange.Redis;
using EnglishLearning.Core.Configuration;
using EnglishLearning.Core.Idempotent.IdempotentAPI.DistributedAccessLock.Abstractions;

namespace EnglishLearning.Core.Idempotent.IdempotentAPI.Cache.Redis;

public static class ConfigureServices
{
    public static IServiceCollection AddIdempotentRedisCache(this IServiceCollection services, IConfiguration configuration)
    {
        var cacheProvider = configuration.GetSection("Redis").Get<RedisConfig>();
        //var asyncPolicy = PollyExtensions.CreateDefaultPolicy(cfg =>
        //{
        //    cfg.Or<RedisServerException>()
        //        .Or<RedisConnectionException>();
        //});

        var redisConnectConfig = new ConfigurationOptions
        {
            EndPoints = { cacheProvider?.Server! },
            Password = cacheProvider?.Password,
            DefaultDatabase = cacheProvider?.DbId
        };
        services.AddSingleton<IIdempotencyCache>(s => new IdempotencyRedisCache(redisConnectConfig, cacheProvider?.Prefix!));

        return services;
    }
}
