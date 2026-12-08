using EnglishLearning.Infrastructure.RedisCache.Interfaces;
using EnglishLearning.Infrastructure.RedisCache.Implements;

namespace EnglishLearning.Infrastructure.RedisCache.Implements;

public class RedisStorage<TRedisConfig> : RedisStorage, IRedisStorage<TRedisConfig>
    where TRedisConfig : IRedisConfig
{

    public RedisStorage(RedisConnection<TRedisConfig> redisConnection)
        : base(redisConnection.WriteConnection, redisConnection.ReadConnection)
    {
        Config = redisConnection.RedisConfig;
    }

    public TRedisConfig Config { get; set; }
}
