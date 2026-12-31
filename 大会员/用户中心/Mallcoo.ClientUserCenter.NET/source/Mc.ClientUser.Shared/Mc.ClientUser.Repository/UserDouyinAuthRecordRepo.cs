using System.Threading.Tasks;
using Mc.ClientUser.BaseRepository.Mongo;
using Mc.ClientUser.Entity.MemberCard;
using Mc.ClientUser.Enum;
using Mc.Mall.Enum;
using MongoDB.Driver;

namespace Mc.ClientUser.Repository
{
    /// <summary>
    /// 用户抖音平台授权记录仓储
    /// </summary>
    public class UserDouyinAuthRecordRepo : ClientUserBaseRepository_Mongo<UserDouyinAuthRecord, long>
    {
        /// <summary>
        /// 按判重键（商场 + 平台用户标识 + 用户ID + 抖音账户ID + 授权类型）查询用户授权记录
        /// </summary>
        /// <param name="mallId">猫酷商场ID，由通知 account_id + open_id 反查会员绑定得到</param>
        /// <param name="refId">平台用户标识（通知 open_id）</param>
        /// <param name="authType">平台授权类型</param>
        /// <param name="userId">猫酷用户ID</param>
        /// <param name="accountId">抖音来客总部账户ID（通知 account_id）</param>
        /// <returns>命中的记录，不存在时返回 null</returns>
        public async Task<UserDouyinAuthRecord> GetByRefAsync(long mallId, string refId, DouyinAuthType authType, long userId, string accountId)
        {
            return await GetAsync(t => t.MallID == mallId && t.RefID == refId
                                       && t.UserID == userId && t.AccountID == accountId
                                       && t.AuthType == authType && t.Status == Status.Normal,
                readPreference: ReadPreference.PrimaryPreferred);
        }

        /// <summary>
        /// 按判重展示键（集团 + 平台用户标识 + 授权类型）查询用户授权记录
        /// </summary>
        /// <param name="groupId">集团ID</param>
        /// <param name="refId">平台用户标识（抖音 open_id）</param>
        /// <param name="authType">平台授权类型</param>
        /// <returns>命中的记录，不存在时返回 null</returns>
        public async Task<UserDouyinAuthRecord> GetByGroupAndRefAsync(long groupId, string refId, DouyinAuthType authType)
        {
            return await GetAsync(t => t.GroupID == groupId && t.RefID == refId
                                       && t.AuthType == authType && t.Status == Status.Normal,
                readPreference: ReadPreference.PrimaryPreferred);
        }

        /// <summary>
        /// 按会员池 + 平台用户标识 + 用户ID + 抖音账户ID + 授权类型查询用户授权记录
        /// </summary>
        /// <param name="userBusinessId">用户会员池ID（商场 MemberPoolID）</param>
        /// <param name="refId">平台用户标识（抖音 open_id）</param>
        /// <param name="authType">平台授权类型</param>
        /// <param name="userId">猫酷用户ID</param>
        /// <param name="accountId">抖音来客总部账户ID（通知 account_id）</param>
        /// <returns>命中的记录，不存在时返回 null</returns>
        public async Task<UserDouyinAuthRecord> GetByUserBusinessAndRefAsync(long userBusinessId, string refId, DouyinAuthType authType, long userId, string accountId)
        {
            return await GetAsync(t => t.UserBusinessID == userBusinessId && t.RefID == refId
                                       && t.UserID == userId && t.AccountID == accountId
                                       && t.AuthType == authType && t.Status == Status.Normal,
                readPreference: ReadPreference.PrimaryPreferred);
        }
    }
}
