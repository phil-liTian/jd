using Mc.ClientUser.API.ContractModel.RiskCenter.Model;
using Mc.ClientUser.Cache;
using Newtonsoft.Json;

namespace Mallcoo.ClientUser.WebApi.RiskCenter;

public class RiskCenterCache
{
    private RiskCenterCacheHelper _cacheBase;

    private static Lazy<RiskCenterCache> _instance = new Lazy<RiskCenterCache>(() => new RiskCenterCache());
    public static RiskCenterCache Instance => _instance.Value;

    private RiskCenterCache()
    {
        _cacheBase = RiskCenterCacheHelper.Instance;
    }

    private string BuildKey(long mallId, string mobile) => $"riskcenter:bizlock:user_{mallId}_{mobile}";

    public async Task<bool> SetAsync(long mallId, string mobile, RiskContext context)
    {
        var key = BuildKey(mallId, mobile);
        var existing = await GetAsync(mallId, mobile);
        TimeSpan expiry;
        if (existing != null)
        {
            if (existing.verifyModeDic != null)
            {
                foreach (var kv in existing.verifyModeDic)
                {
                    if (context.verifyModeDic == null || !context.verifyModeDic.ContainsKey(kv.Key))
                        context.PutVerifyMode(kv.Key, kv.Value.verifyMode);
                }
            }
            var remainTtl = await _cacheBase.GetKeyTimeToLiveAsync(key);
            expiry = remainTtl.HasValue && remainTtl.Value > TimeSpan.Zero
                ? remainTtl.Value
                : TimeSpan.FromMinutes(10);
        }
        else
        {
            expiry = TimeSpan.FromMinutes(10);
        }

        return await _cacheBase.StringSetRawAsync(key, JsonConvert.SerializeObject(context), expiry);
    }

    public async Task<RiskContext> GetAsync(long mallId, string mobile)
    {
        var json = await _cacheBase.StringGetRawAsync(BuildKey(mallId, mobile));
        if (string.IsNullOrEmpty(json))
            return null;
        return JsonConvert.DeserializeObject<RiskContext>(json);
    }

    public Task<bool> RemoveAsync(long mallId, string mobile)
    {
        return _cacheBase.RemoveAsync(BuildKey(mallId, mobile));
    }


    #region 为mallid+openid设置风控中心的缓存 - 支付宝场景

    /// <summary>
    /// 为mallid+openid设置风控中心的缓存 - 支付宝场景
    /// </summary>
    /// <param name="mallID"></param>
    /// <param name="openId"></param>
    /// <param name="value"></param>
    /// <returns></returns>

    public Task<bool> SetByOpenIDAsync(long mallID, string openId, string value)
    {
        if (string.IsNullOrEmpty(openId))
        {
            return Task.FromResult(false);
        }

        var ts = TimeSpan.FromMinutes(2);

        var key = "riskcenter_alipay_" + mallID + "_" + openId;

        return _cacheBase.SetAsync<string>(key, value, ts);
    }


    /// <summary>
    /// 
    /// </summary>
    /// <param name="dynamicMemberNo"></param>
    /// <returns></returns>
    public async Task<string> GetByOpenIDAsync(long mallID, string openId)
    {
        if (string.IsNullOrEmpty(openId))
        {
            return null;
        }

        var key = "riskcenter_alipay_" + mallID + "_" + openId;

        return await _cacheBase.GetAsync<string>(key);
    }

    #endregion
}
