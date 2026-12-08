using System.ComponentModel.DataAnnotations;

namespace EnglishLearning.Infrastructure.RedisCache.Implements;

public enum RedisConnectionConfig
{
    [Display(Name = "Redis:Servers")] Server,
    [Display(Name = "Redis:Password")] Password,
    [Display(Name = "Redis:DbId")] DbId,
    [Display(Name = "Redis:LogDbId")] LogDbId
}
