using Mc.ClientUser.BaseRepository.Mongo;
using Mc.ClientUser.Entity.Task;
using MongoDB.Driver;
using System.Threading.Tasks;

namespace Mc.ClientUser.Repository
{
    public class WxWhiteBoxJoinRewardPendingTaskLogRepo : ClientUserBaseRepository_Mongo<WxWhiteBoxJoinRewardPendingTaskLog, long>
    {
        /// <summary>
        /// 判重：该活动积分是否已成功发放（成功记录归档后 Pending 已删除）
        /// </summary>
        public async Task<bool> ExistsByDedupKeyAsync(long groupID, long userBusinessID, string mobile, string activityID)
        {
            if (string.IsNullOrWhiteSpace(mobile) || string.IsNullOrWhiteSpace(activityID))
            {
                return false;
            }
            return await ExistsAsync(
                t => t.GroupID == groupID
                  && t.UserBusinessID == userBusinessID
                  && t.Mobile == mobile
                  && t.ActivityID == activityID,
                readPreference: ReadPreference.PrimaryPreferred);
        }
    }
}
