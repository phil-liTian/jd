using System.Threading.Tasks;
using Mc.ClientUser.Entity;
using Mc.Mall.Enum;
using MongoDB.Driver;

namespace Mc.ClientUser.Repository;

/// <summary>
/// 给第三方生成的临时卡号记录
/// </summary>
public class MallCardDistributeRecordRepo : BaseRepository.Mongo.ClientUserConsumeBaseRepository_Mongo<MallCardDistributeRecord, long>
{
    public async Task<MallCardDistributeRecord> GetAsync(long userId, long mallId, SNSType snsType)
    {
        return await base.GetAsync(x => x.UserID == userId && x.MallID == mallId && x.SNSType == snsType);
    }

    /// <summary>
    /// 取正常态临时卡号（美团注销软删后重开卡须用此方法，避免命中已删记录）
    /// </summary>
    public async Task<MallCardDistributeRecord> GetNormalAsync(long userId, long mallId, SNSType snsType)
    {
        return await base.GetAsync(x => x.UserID == userId && x.MallID == mallId && x.SNSType == snsType && x.Status == Status.Normal);
    }

    public async Task<MallCardDistributeRecord> GetByMsgAsync(long mallId, SNSType snsType, string msgId)
    {
        return await base.GetAsync(x => x.MallID == mallId && x.SNSType == snsType && x.MsgID == msgId, readPreference: ReadPreference.PrimaryPreferred);
    }
}