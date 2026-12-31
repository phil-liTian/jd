using System;
using System.Threading.Tasks;
using Mc.ClientUser.Cache;
using Mc.ClientUser.Util;

namespace Mc.ClientUser.API.Business.Cache;

public class WeixinMemberCache
{
    private readonly CacheBase cacheBase;


    #region Instance

    private static Lazy<WeixinMemberCache> _instance = new Lazy<WeixinMemberCache>(() => new WeixinMemberCache());
    public static WeixinMemberCache Instance => _instance.Value;

    private WeixinMemberCache()
    {
        cacheBase = new CacheBase();
    }

    #endregion
    
    /// <summary>
    /// 根据小程序OpenID获取缓存的H5的OpenId
    /// </summary>
    /// <param name="mallId">商场Id</param>
    /// <param name="miniOpenId">微信小程序OpenId</param>
    /// <param name="openId">微信公众号OpenId</param>
    public async Task SetOpenIdByMiniOpenIdAsync(long mallId, string miniOpenId, string openId)
    {
        try
        {
            if (string.IsNullOrWhiteSpace(miniOpenId) || string.IsNullOrWhiteSpace(openId))
            {
                return;
            }

            var key = $"uc_wx_member_card:{mallId}:{miniOpenId}";

            await cacheBase.SetAsync<string>(key, openId, TimeSpan.FromMinutes(30));
        }
        catch (Exception ex)
        {
            Loger.GetInstance.LogInfo("微信会员卡关联公众号OpenId缓存失败(-1)：" + ex.Message);
        }
    }
    
    /// <summary>
    /// 根据小程序OpenID获取缓存的H5的OpenId
    /// </summary>
    /// <param name="mallId">商场Id</param>
    /// <param name="miniOpenId">微信小程序OpenId</param>
    public async Task<string> GetOpenIdByMiniOpenIdAsync(long mallId, string miniOpenId)
    {
        try
        {
            if (string.IsNullOrWhiteSpace(miniOpenId))
            {
                return string.Empty;
            }

            var key = $"uc_wx_member_card:{mallId}:{miniOpenId}";

            return await cacheBase.GetAsync<string>(key);
        }
        catch (Exception ex)
        {
            Loger.GetInstance.LogInfo("微信会员卡获取公众号OpenId缓存失败(-1)：" + ex.Message);
            return string.Empty;
        }
    }
}