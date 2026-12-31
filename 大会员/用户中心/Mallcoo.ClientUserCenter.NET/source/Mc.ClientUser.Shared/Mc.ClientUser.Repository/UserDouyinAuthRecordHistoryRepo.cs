using System.Threading.Tasks;
using MallCoo.Framework.MongoDB;
using Mc.ClientUser.BaseRepository.Mongo;
using Mc.ClientUser.Entity.MemberCard;
using Mc.ClientUser.Enum;
using Mc.Mall.Enum;
using MongoDB.Driver;

namespace Mc.ClientUser.Repository
{
    /// <summary>
    /// 用户抖音平台授权记录历史仓储
    /// </summary>
    public class UserDouyinAuthRecordHistoryRepo : ClientUserBaseRepository_Mongo<UserDouyinAuthRecordHistory, long>
    {
        /// <summary>
        /// 查询最近一次授权成功（status=已授权）的历史快照，用于客服台展示「最近授权成功时间」
        /// </summary>
        public async Task<UserDouyinAuthRecordHistory> GetLastAuthorizedAsync(long groupId, string refId, DouyinAuthType authType)
        {
            return await GetAsync(
                t => t.GroupID == groupId && t.RefID == refId
                     && t.AuthType == authType && t.AuthStatus == DouyinAuthStatus.Authorized
                     && t.Status == Status.Normal,
                sortExp: t => t.EventTime,
                sortType: SortType.Descending,
                readPreference: ReadPreference.PrimaryPreferred);
        }

        /// <summary>
        /// 按会员池查询最近一次授权成功历史快照，用于客服台展示「最近授权成功时间」
        /// </summary>
        /// <param name="userBusinessId">用户会员池ID（商场 MemberPoolID）</param>
        /// <param name="refId">平台用户标识（抖音 open_id）</param>
        /// <param name="authType">平台授权类型</param>
        public async Task<UserDouyinAuthRecordHistory> GetLastAuthorizedByUserBusinessAsync(long userBusinessId, string refId, DouyinAuthType authType)
        {
            return await GetAsync(
                t => t.UserBusinessID == userBusinessId && t.RefID == refId
                     && t.AuthType == authType && t.AuthStatus == DouyinAuthStatus.Authorized
                     && t.Status == Status.Normal,
                sortExp: t => t.EventTime,
                sortType: SortType.Descending,
                readPreference: ReadPreference.PrimaryPreferred);
        }

        /// <summary>
        /// 按商场查询最近一次授权成功历史快照（单商场配置 UserBusinessID=0 时使用）
        /// </summary>
        /// <param name="mallId">猫酷商场ID</param>
        /// <param name="refId">平台用户标识（抖音 open_id）</param>
        /// <param name="userId">用户uid</param>
        /// <param name="authType">平台授权类型</param>
        public async Task<UserDouyinAuthRecordHistory> GetLastAuthorizedByMallAndRefAsync(long mallId, string refId,long userId ,DouyinAuthType authType)
        {
            return await GetAsync(
                t => t.MallID == mallId && t.RefID == refId
                     && t.UserID==userId
                     && t.AuthType == authType && t.AuthStatus == DouyinAuthStatus.Authorized
                     && t.Status == Status.Normal,
                sortExp: t => t.EventTime,
                sortType: SortType.Descending,
                readPreference: ReadPreference.PrimaryPreferred);
        }
    }
}
