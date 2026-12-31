using Mc.ClientUser.Entity.MemberCard;
using Mc.Mall.Entity.PageBuild;
using Mc.Mall.Enum;
using MongoDB.Driver;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace Mc.ClientUser.Repository;

/// <summary>
/// 抖音会员卡配置
/// </summary>
public class DouyinMemberCardConfigRepo : ClientUserBase_OPLog_Repository_Mongo<DouyinMemberCardConfig, long>
{



    /// <summary>
    /// 根据抖音来客品牌ID获取配置
    /// </summary>
    public async Task<List<DouyinMemberCardConfig>> GetByAccountIdAsync(string accountId)
    {
       return await GetListAsync(t => t.AccountId == accountId && t.Status == Status.Normal && t.IsOpen == true);

    }


    /// <summary>
    /// 获取mallId
    /// </summary>
    public async Task<long> GetMallIdAsync(string poiId, string douyinId, string accountId)
    {
        // 优先使用poi_id
        if (!string.IsNullOrWhiteSpace(poiId))
        {
            var configs = await GetListAsync(t => t.AccountId == accountId && t.PoiMallMapping.Any(pm => pm.PoiId == poiId) && t.Status == Status.Normal && t.IsOpen == true, limit: 1);
            if (configs.Count > 0)
            {
                return configs[0].PoiMallMapping.FirstOrDefault(pm => pm.PoiId == poiId).MallId;
            }
        }
        // poid查不到使用主播id
        if (!string.IsNullOrWhiteSpace(douyinId))
        {
            var configs = await GetListAsync(t => t.AccountId == accountId && t.PoiMallMapping.Any(pm => pm.DouYinId == douyinId) && t.Status == Status.Normal && t.IsOpen == true, limit: 1);
            if (configs.Count > 0)
            {
                return configs[0].PoiMallMapping.FirstOrDefault(pm => pm.DouYinId == douyinId).MallId;
            }
        }
        return 0;
    }

    /// <summary>
    /// 获取数据(授权成功通知)
    /// </summary>
    /// <param name="configeType"></param>
    /// <param name="mallId"></param>
    /// <param name="userBusinessID"></param>
    /// <returns></returns>
    public async Task<DouyinMemberCardConfig> GetForAuthNotify(int configeType, long? mallId, long? userBusinessID)
    {
        List<FilterDefinition<DouyinMemberCardConfig>> filterList = new List<FilterDefinition<DouyinMemberCardConfig>>();
        filterList.Add(Filter.Eq(x => x.ConfigType, configeType));
        if (mallId.HasValue && mallId>0)
        {
            filterList.Add(Filter.Eq(x => x.MallID, mallId.Value));
        }
        if (userBusinessID.HasValue && userBusinessID > 0)
        {
            filterList.Add(Filter.Eq(x => x.UserBusinessID, userBusinessID.Value));
        }
        var filter = Filter.And(filterList);

        return await GetAsync(filter,readPreference: ReadPreference.PrimaryPreferred);
    }
}