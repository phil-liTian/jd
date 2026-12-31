using System;
using System.Threading.Tasks;
using Mc.ClientUser.Cache;
using Mc.ClientUser.Util;

namespace Mc.ClientUser.API.Business.Cache;

public class YunshanfuCache
{
    private readonly CacheBase cacheBase;


    #region Instance

    private static Lazy<YunshanfuCache> _instance = new Lazy<YunshanfuCache>(() => new YunshanfuCache());
    public static YunshanfuCache Instance => _instance.Value;

    private YunshanfuCache()
    {
        cacheBase = new CacheBase();
    }

    #endregion

    /// <summary>
    /// 根据authCode缓存云闪付Token（openID + accessToken）
    /// </summary>
    public async Task SetTokenByAuthCodeAsync(long mallId, string authCode, string appId, string openId, string accessToken)
    {
        try
        {
            if (string.IsNullOrWhiteSpace(authCode) || string.IsNullOrWhiteSpace(appId) || string.IsNullOrWhiteSpace(openId))
            {
                return;
            }

            var key = $"uc_yunshanfu_card:{mallId}:{authCode}:{appId}";
            var value = $"{openId}\n{accessToken}";

            await cacheBase.SetAsync<string>(key, value, TimeSpan.FromMinutes(15));
        }
        catch (Exception ex)
        {
            Loger.GetInstance.LogInfo("云闪付Token缓存失败(-1)：" + ex.Message);
        }
    }

    /// <summary>
    /// 根据authCode获取缓存的云闪付Token
    /// </summary>
    public async Task<(string openId, string accessToken)> GetTokenByAuthCodeAsync(long mallId, string authCode, string appId)
    {
        try
        {
            if (string.IsNullOrWhiteSpace(authCode) || string.IsNullOrWhiteSpace(appId))
            {
                return (string.Empty, string.Empty);
            }

            var key = $"uc_yunshanfu_card:{mallId}:{authCode}:{appId}";
            var value = await cacheBase.GetAsync<string>(key);
            if (string.IsNullOrWhiteSpace(value))
            {
                return (string.Empty, string.Empty);
            }

            var parts = value.Split('\n');
            return (parts[0], parts.Length > 1 ? parts[1] : string.Empty);
        }
        catch (Exception ex)
        {
            Loger.GetInstance.LogInfo("云闪付Token缓存失败(-2)：" + ex.Message);
            return (string.Empty, string.Empty);
        }
    }
}
