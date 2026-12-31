using Mc.ClientUser.BaseRepository.Mongo;
using Mc.ClientUser.Entity.Task;
using Mc.ClientUser.Enum;
using Mc.Mall.Enum;
using MongoDB.Driver;
using System;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace Mc.ClientUser.Repository
{
    public class WxWhiteBoxJoinRewardPendingTaskRepo : ClientUserBaseRepository_Mongo<WxWhiteBoxJoinRewardPendingTask, long>
    {
        /// <summary>
        /// 判重查询：GroupID + UserBusinessID + Mobile + ActivityID + Status.Normal
        /// </summary>
        public async Task<WxWhiteBoxJoinRewardPendingTask> GetByDedupKeyAsync(long groupID, long userBusinessID, string mobile, string activityID)
        {
            return await GetAsync(
                t => t.GroupID == groupID
                  && t.UserBusinessID == userBusinessID
                  && t.Mobile == mobile
                  && t.ActivityID == activityID
                  && t.Status == Status.Normal,
                readPreference: ReadPreference.PrimaryPreferred);
        }

        /// <summary>
        /// 失败任务重新激活为待处理
        /// </summary>
        public async Task ReactivateFailedAsync(long id)
        {
            await FindOneAndUpdateAsync(
                t => t.ID == id && t.ProcessState == ProcessState.Fail && t.Status == Status.Normal,
                Update.Set(t => t.ProcessState, ProcessState.NotProcess)
                      .Set(t => t.IsLocked, false)
                      .Set(t => t.ErrMessage, null)
                      .Set(t => t.UpdateTime, DateTime.Now),
                writeConcern: WriteConcern.Acknowledged);
        }

        /// <summary>
        /// 参考 WxMemberUserSNSInfo UserID 绑定：按集团会员池+手机号回填 UserID=0 的任务
        /// </summary>
        public async Task BindUserIDAsync(long groupID, long userBusinessID, string mobile, long userID)
        {
            if (userID <= 0 || string.IsNullOrWhiteSpace(mobile))
            {
                return;
            }
            await UpdateManyAsync(
                t => t.GroupID == groupID
                  && t.UserBusinessID == userBusinessID
                  && t.Mobile == mobile
                  && t.UserID == 0
                  && t.Status == Status.Normal,
                Update.Set(t => t.UserID, userID).Set(t => t.UpdateTime, DateTime.Now),
                writeConcern: WriteConcern.Acknowledged);
        }

        /// <summary>
        /// 拉取待推送 TSP 的任务（UserID>0，未锁定，未处理）
        /// </summary>
        public async Task<List<WxWhiteBoxJoinRewardPendingTask>> GetPendingListAsync(int limit = 50)
        {
            var filterList = new List<FilterDefinition<WxWhiteBoxJoinRewardPendingTask>>();
            filterList.Add(Filter.Eq(t => t.ProcessState, ProcessState.NotProcess));
            filterList.Add(Filter.Eq(t => t.Status, Status.Normal));
            filterList.Add(Filter.Ne(t => t.IsLocked, true));
            filterList.Add(Filter.Gt(t => t.UserID, 0L));
            filterList.Add(Filter.Lt(t => t.CreateTime, DateTime.Now.AddSeconds(-2)));
            var filter = Filter.And(filterList);
            return await GetListAsync(filter, null, Sort.Ascending(t => t.CreateTime),
                readPreference: ReadPreference.PrimaryPreferred,
                limit: limit, skip: 0);
        }

        public async Task EnqueueSuccessAsync(List<long> ids)
        {
            await UpdateManyAsync(x => ids.Contains(x.ID),
                Update.Set(x => x.IsLocked, true).Set(x => x.UpdateTime, DateTime.Now),
                writeConcern: WriteConcern.Acknowledged);
        }

        public async Task EnqueueFailAsync(List<long> ids)
        {
            await UpdateManyAsync(x => ids.Contains(x.ID),
                Update.Set(x => x.IsLocked, false).Set(x => x.UpdateTime, DateTime.Now),
                writeConcern: WriteConcern.Acknowledged);
        }

        public async Task<WxWhiteBoxJoinRewardPendingTask> DequeueAsync(long id)
        {
            return await FindOneAndUpdateAsync(
                x => x.ID == id
                  && x.Status == Status.Normal
                  && (x.ProcessState == ProcessState.NotProcess
                   || (x.ProcessState == ProcessState.Processing && DateTime.Now.AddMinutes(-40) > x.RunTime)),
                Update.Set(x => x.ProcessState, ProcessState.Processing)
                      .Inc(x => x.RunNumber, 1)
                      .Set(x => x.RunTime, DateTime.Now)
                      .Set(x => x.UpdateTime, DateTime.Now),
                writeConcern: WriteConcern.Acknowledged);
        }

        public async Task DequeueSuccessAsync(long id)
        {
            await FindOneAndUpdateAsync(t => t.ID == id,
                Update.Set(t => t.ProcessState, ProcessState.Success)
                      .Set(t => t.UpdateTime, DateTime.Now),
                writeConcern: WriteConcern.Acknowledged);
        }

        public async Task DequeueFailedAsync(long id, string message)
        {
            await FindOneAndUpdateAsync(t => t.ID == id,
                Update.Set(t => t.ErrMessage, message)
                      .Set(t => t.ProcessState, ProcessState.Fail)
                      .Set(t => t.IsLocked, false)
                      .Set(t => t.UpdateTime, DateTime.Now),
                writeConcern: WriteConcern.Acknowledged);
        }

        public async Task UnDequeueAsync(long id)
        {
            await FindOneAndUpdateAsync(
                t => t.ID == id && t.ProcessState == ProcessState.Processing,
                Update.Set(t => t.ProcessState, ProcessState.NotProcess)
                      .Set(t => t.IsLocked, false)
                      .Set(t => t.UpdateTime, DateTime.Now),
                writeConcern: WriteConcern.Acknowledged);
        }
    }
}
