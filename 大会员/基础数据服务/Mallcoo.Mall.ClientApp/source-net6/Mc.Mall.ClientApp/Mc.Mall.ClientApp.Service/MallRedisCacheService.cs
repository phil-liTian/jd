using Microsoft.Extensions.Configuration;
using StackExchange.Redis;

namespace Mc.Mall.ClientApp.Service;

public class MallRedisCacheService
{
    /// <summary>
    /// Redis的Key默认分隔符
    /// </summary>
    private const string DEFAULT_SPERATOR = ":";
    
    private readonly IDatabase _database;
    
    public MallRedisCacheService(IConfiguration configuration)
    {
        var connectionString = configuration.GetSection("Cache_Mall").Get<string>();
        var connectionMultiplexer = ConnectionMultiplexer.Connect(connectionString);
        _database = connectionMultiplexer.GetDatabase();
    }

    /// <summary>
    /// 加锁（默认加锁时长：10秒）
    /// </summary>
    /// <param name="prefix">Key前缀</param>
    /// <param name="values">Key的后缀组合值</param>
    /// <returns>true: 加锁成功</returns>
    public async Task<bool> LockTakeAsync(string prefix, params object[] values)
    {
        return await LockTakeAsync(TimeSpan.FromSeconds(3), prefix, values);
    }
    
    /// <summary>
    /// 加锁
    /// </summary>
    /// <param name="timeSpan">加锁时长</param>
    /// <param name="prefix">Key前缀</param>
    /// <param name="values">Key的后缀组合值</param>
    /// <returns>true: 加锁成功</returns>
    public async Task<bool> LockTakeAsync(TimeSpan timeSpan, string prefix, params object[] values)
    {
        if (timeSpan == TimeSpan.Zero)
        {
            timeSpan = TimeSpan.FromSeconds(3);
        }
        var cacheKey = $"{prefix}{DEFAULT_SPERATOR}{string.Join(DEFAULT_SPERATOR, values)}";
        return await _database.LockTakeAsync(cacheKey, Environment.MachineName, timeSpan);
    }
}