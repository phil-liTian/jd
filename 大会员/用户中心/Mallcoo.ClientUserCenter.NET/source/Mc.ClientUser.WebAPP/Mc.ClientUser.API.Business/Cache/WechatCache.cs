using System;
using System.Threading.Tasks;
using Mc.ClientUser.Cache;
using Mc.ClientUser.Util;

namespace Mc.ClientUser.API.Business.Cache;

public class WechatCache
{
    private readonly CacheBase cacheBase;

    private readonly static string defaultAppId= "0101";

    #region Instance

    private static Lazy<WechatCache> _instance = new Lazy<WechatCache>(() => new WechatCache());
    public static WechatCache Instance => _instance.Value;

    private WechatCache()
    {
        cacheBase = new CacheBase();
    }

    #endregion

    /// <summary>
    /// 根据authCode设置缓存的H5的OpenId
    /// </summary>
    /// <param name="mallId">商场Id</param>
    /// <param name="miniOpenId">微信小程序OpenId</param>
    /// <param name="openId">微信公众号OpenId</param>
    public async Task SetOpenIdByAuthCodeAsync(long mallId, string authCode, string appId, string openId)
    {
        try
        {
            if (string.IsNullOrWhiteSpace(appId))
            {
                appId=defaultAppId;
            }

            if (string.IsNullOrWhiteSpace(authCode) || string.IsNullOrWhiteSpace(appId) || string.IsNullOrWhiteSpace(openId))
            {
                return;
            }

            var key = $"uc_we_chat_card:{mallId}:{authCode}:{appId}";

            await cacheBase.SetAsync<string>(key, openId, TimeSpan.FromMinutes(15));
        }
        catch (Exception ex)
        {
            Loger.GetInstance.LogInfo("公众号OpenId缓存失败(-1)：" + ex.Message);
        }
    }
    
    /// <summary>
    /// 根据小程序OpenID获取缓存的H5的OpenId
    /// </summary>
    /// <param name="mallId">商场Id</param>
    /// <param name="miniOpenId">微信小程序OpenId</param>
    public async Task<string> GetOpenIdByAuthCodeAsync(long mallId, string authCode, string appId)
    {
        try
        {
            if (string.IsNullOrWhiteSpace(appId))
            {
                appId = defaultAppId;
            }

            if (string.IsNullOrWhiteSpace(authCode) || string.IsNullOrWhiteSpace(appId))
            {
                return string.Empty;
            }

            var key = $"uc_we_chat_card:{mallId}:{authCode}:{appId}";

            return await cacheBase.GetAsync<string>(key);
        }
        catch (Exception ex)
        {
            Loger.GetInstance.LogInfo("微公众号OpenId缓存失败(-2)：" + ex.Message);
            return string.Empty;
        }
    }
}