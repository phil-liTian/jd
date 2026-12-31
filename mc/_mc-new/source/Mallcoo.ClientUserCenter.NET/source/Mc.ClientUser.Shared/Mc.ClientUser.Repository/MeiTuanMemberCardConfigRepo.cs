using System.Collections.Generic;
using System.Threading.Tasks;
using Mc.ClientUser.Entity.MemberCard;
using Mc.Mall.Enum;
using MongoDB.Driver;

namespace Mc.ClientUser.Repository;

/// <summary>
/// 美团点评会员卡配置
/// </summary>
public class MeiTuanMemberCardConfigRepo : ClientUserBase_OPLog_Repository_Mongo<MeiTuanMemberCardConfig, long>
{
    /// <summary>
    /// 根据商场ID获取美团配置
    /// </summary>
    /// <param name="mallId">商场ID</param>
    /// <returns></returns>
    public async Task<MeiTuanMemberCardConfig> GetByMallIdAsync(long mallId)
    {
        if (mallId < 1)
        {
            return null;
        }

        var filters = new List<FilterDefinition<MeiTuanMemberCardConfig>>
        {
            Filter.Eq(x => x.MallID, mallId),
            Filter.Eq(x => x.Status, Status.Normal)
        };
        var filter = Filter.And(filters);
        return await GetAsync(filter, null);
    }

    /// <summary>
    /// 根据商场ID获取美团配置是否开启
    /// </summary>
    /// <param name="mallId">商场ID</param>
    /// <returns></returns>
    public async Task<bool> IsEnabledAsync(long mallId)
    {
        if (mallId < 1)
        {
            return false;
        }

        var filters = new List<FilterDefinition<MeiTuanMemberCardConfig>>
        {
            Filter.Eq(x => x.MallID, mallId),
            Filter.Eq(x => x.IsEnabled, true),
            Filter.Eq(x => x.Status, Status.Normal)
        };
        var filter = Filter.And(filters);
        return await ExistsAsync(filter, null);
    }

    /// <summary>
    /// 根据美团门店id（混淆）获取美团配置
    /// </summary>
    /// <param name="opOpiId">美团门店id（混淆）</param>
    /// <param name="snsType">所属平台，美团-MT，大众点评-DP</param>
    /// <returns></returns>
    public async Task<MeiTuanMemberCardConfig> GetByOpOpiIdAsync(string opOpiId, SNSType snsType)
    {
        if (string.IsNullOrWhiteSpace(opOpiId))
        {
            return null;
        }

        var filters = new List<FilterDefinition<MeiTuanMemberCardConfig>>
        {
            Filter.Eq(x => x.Status, Status.Normal)
        };
        if (snsType == SNSType.MeiTuanByMT)
        {
            filters.Add(Filter.Eq(x => x.OpMeiTuanPoiId, opOpiId));
        }
        else if (snsType == SNSType.MeiTuanByDP)
        {
            filters.Add(Filter.Eq(x => x.OpDianPingPoiId, opOpiId));
        }
        else
        {
            return null;
        }

        var filter = Filter.And(filters);
        return await GetAsync(filter, null);
    }

    public async Task CreateAsync(MeiTuanMemberCardConfig entity)
    {
        await InsertAsync(entity, writeConcern: WriteConcern.Acknowledged);
    }

    public async Task UpdateAsync(MeiTuanMemberCardConfig entity)
    {
        var filters = new List<FilterDefinition<MeiTuanMemberCardConfig>>
        {
            Filter.Eq(x => x.ID, entity.ID),
            Filter.Eq(x => x.MallID, entity.MallID)
        };
        var filter = Filter.And(filters);

        var update = Builders<MeiTuanMemberCardConfig>.Update
            .Set(x => x.IsEnabled, entity.IsEnabled)
            .Set(x => x.IsEnablePointAuth, entity.IsEnablePointAuth)
            .Set(x => x.MeiTuanPoiId, entity.MeiTuanPoiId)
            .Set(x => x.DianPingPoiId, entity.DianPingPoiId)
            .Set(x => x.OpMeiTuanPoiId, entity.OpMeiTuanPoiId)
            .Set(x => x.OpDianPingPoiId, entity.OpDianPingPoiId)
            .Set(x => x.OpMeiTuanPoiIdErrMsg, entity.OpMeiTuanPoiIdErrMsg)
            .Set(x => x.OpDianPingPoiIdErrMsg, entity.OpDianPingPoiIdErrMsg)
            .Set(x => x.Updator, entity.Updator)
            .Set(x => x.UpdatorID, entity.UpdatorID)
            .Set(x => x.UpdateTime, entity.UpdateTime);
        await UpdateOneAsync(filter, update, writeConcern: WriteConcern.Acknowledged);
    }
}