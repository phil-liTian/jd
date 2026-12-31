using System;
using System.Threading.Tasks;
using StackExchange.Redis;

namespace Mc.ClientUser.Cache;

public class RiskCenterCacheHelper : RiskCenterCacheBase
{
    private static Lazy<RiskCenterCacheHelper> _instance = new Lazy<RiskCenterCacheHelper>(() => new RiskCenterCacheHelper());
    public static RiskCenterCacheHelper Instance => _instance.Value;

    private RiskCenterCacheHelper() : base()
    {
    }

    public Task<TimeSpan?> GetKeyTimeToLiveAsync(string key)
    {
        return Database.KeyTimeToLiveAsync(key);
    }

    public async Task<string> StringGetRawAsync(string key)
    {
        var value = await Database.StringGetAsync(key);
        return value.HasValue ? (string)value : null;
    }

    public Task<bool> StringSetRawAsync(string key, string value, TimeSpan expiry)
    {
        return Database.StringSetAsync(key, value, expiry);
    }
}
