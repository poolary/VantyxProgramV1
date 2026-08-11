using ECommerce.Data;
using Microsoft.EntityFrameworkCore.Storage.ValueConversion.Internal;
using StackExchange.Redis;
using Xunit;

namespace ECommerce.Services.Auth;


public class CacheService
{
    private readonly IDatabase _redis;

    public CacheService(IConnectionMultiplexer connectionMultiplexer)
    {
        _redis = connectionMultiplexer.GetDatabase();
    }

    public async Task SetAsync(string key, string value, TimeSpan expire) 
    {
        await _redis.StringSetAsync(key, value, expire);
    }

    public async Task<string> GetAsync(string key)
    => await _redis.StringGetAsync(key);

    public async Task DeleteByKeyAsync(string key) 
    {
        await _redis.KeyDeleteAsync(key);
    }
}

 