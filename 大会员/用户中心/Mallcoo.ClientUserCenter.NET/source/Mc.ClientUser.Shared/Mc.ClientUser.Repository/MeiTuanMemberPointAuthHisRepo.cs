using System;
using System.Threading.Tasks;
using MallCoo.Framework.MongoDB;
using Mc.ClientUser.Entity.MemberCard;
using Mc.Mall.Enum;
using MongoDB.Driver;
using MongoDB.Repository;

namespace Mc.ClientUser.Repository;

/// <summary>
/// 美团点评会员卡无感积分授权记录
/// </summary>
public class MeiTuanMemberPointAuthHisRepo : BaseRepository.Mongo.ClientUserConsumeBaseRepository_Mongo<MeiTuanMemberPointAuthHis, long>
{
    public async Task<MeiTuanMemberPointAuthHis> GetAsync(long mallId,string uniqueId)
    {
        return await base.GetAsync(x => x.UniqueId == uniqueId && x.MallID == mallId);
    }

    /// <summary>
    /// 按用户取最新一条授权记录（含软删，供客服台展示）
    /// </summary>
    public async Task<MeiTuanMemberPointAuthHis> GetLatestByUserAsync(long mallId, long userId, SNSType snsType)
    {
        return await base.GetAsync(
            x => x.MallID == mallId && x.UserID == userId && x.SNSType == snsType,
            sortExp: t => t.CreateTime,
            sortType: SortType.Descending);
    }

    /// <summary>
    /// 注销时软删该用户该平台下全部正常授权记录，并刷 UpdateTime 作为解绑时间
    /// </summary>
    public async Task SoftDeleteNormalByUserAsync(long mallId, long userId, SNSType snsType, DateTime updateTime)
    {
        await UpdateManyAsync(
            x => x.MallID == mallId && x.UserID == userId && x.SNSType == snsType && x.Status == Status.Normal,
            Builders<MeiTuanMemberPointAuthHis>.Update.Set(t => t.Status, Status.Deleted).Set(t => t.UpdateTime, updateTime));
    }
}
