using Mc.CardVoucher.Entity;
using Mc.CardVoucher.Enum;
using Mc.CardVoucher.Repository.Mongo;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using MongoDB.Driver;

namespace Mc.CardVoucher.TS.Repository.TaskR
{
    /// <summary>
    /// 后台发券任务发券结束后给对应用户推送消息通知任务表 仓储
    /// </summary>
    public class MpSendUserMsgTaskRepository : Ext_CardVoucherBaseRepositoryAsync_Mongo<MpSendUserMsgTask, long>
    {
        /// <summary>
        /// 需要处理的任务状态
        /// </summary>
        private List<TaskStatusEnum> needHandleTaskStatusList = new List<TaskStatusEnum>() { TaskStatusEnum.Wait, TaskStatusEnum.Fail };

        #region 任务获取及处理
        /// <summary>
        /// 获取一批待处理任务
        /// </summary>
        /// <param name="maxCount"></param>
        /// <param name="limit"></param>
        /// <returns></returns>
        public async Task<List<MpSendUserMsgTask>> GetWaitList(int maxCount, int limit)
        {
            //只获取最近3天的需要处理的任务
            var filter = Filter.Where(x => needHandleTaskStatusList.Contains(x.TaskStatus) && x.Count < maxCount && x.ExecTime <= DateTime.Now
            && x.CreateTime >= DateTime.Now.AddDays(-3));

            return await GetListAsync(filter, limit: limit, readPreference: ReadPreference.PrimaryPreferred);
        }

        /// <summary>
        /// 结束任务
        /// </summary>
        /// <param name="id"></param>
        /// <param name="desc"></param>
        /// <param name="taskStatus"></param>
        /// <param name="execTime"></param>
        /// <returns></returns>
        public async Task Finish(long id, string desc, TaskStatusEnum taskStatus, DateTime? execTime)
        {
            var filter = Filter.Where(x => x.ID == id);
            var update = Update.Set(x => x.TaskStatus, taskStatus).Inc(x => x.Count, 1).Set(x => x.Desc, desc).Set(x => x.UpdateTime, DateTime.Now);
            if (execTime.HasValue)
            {
                update = update.Set(x => x.ExecTime, execTime);
            }

            await UpdateOneAsync(filter, update, writeConcern: WriteConcern.Acknowledged);
        }
        #endregion



        #region 添加一条指定后台发券的用户推送任务
        /// <summary>
        /// 添加一条指定后台发券的用户推送任务
        /// </summary>
        /// <param name="info"></param>
        /// <returns></returns>
        public async Task<MpSendUserMsgTask> Add(MPPutInInfoTRuleInfo info)
        {
            var filter = Filter.Where(x => x.UserID == info.UserID && x.MPPutInCouponRuleID == info.MPPutInCouponRuleID);
            MpSendUserMsgTask task = await GetAsync(filter, readPreference: MongoDB.Driver.ReadPreference.PrimaryPreferred);

            #region 当前没有时，新增一条记录
            if (task == null)
            {
                task = GetEntityForMPPutInInfoTRuleInfo(info);
                try
                {
                    await InsertAsync(task, MongoDB.Driver.WriteConcern.Acknowledged);
                    return task;
                }
                catch (Exception ex)
                {
                    //一般是因为并发触发了唯一索引报错，所以此处再获取一次
                    task = await GetAsync(filter, readPreference: MongoDB.Driver.ReadPreference.PrimaryPreferred);
                }
            }
            if (task == null) { return null; }
            #endregion

            //如果已经有数据了则累计数量
            var update = Update.Inc(x => x.SuccessCount, 1).Set(x => x.ExecTime, DateTime.Now).Set(x => x.UpdateTime, DateTime.Now);
            return await FindOneAndUpdateAsync(filter, update);
        }


        /// <summary>
        /// 将后台发券明细信息转换为对应的用户消息推送任务
        /// </summary>
        /// <param name="info"></param>
        /// <returns></returns>
        private static MpSendUserMsgTask GetEntityForMPPutInInfoTRuleInfo(MPPutInInfoTRuleInfo info)
        {
            return new MpSendUserMsgTask()
            {
                MallID = info.MallID,
                MPPutInCouponRuleID = info.MPPutInCouponRuleID,
                UserID = info.UserID,
                Mobile = info.PhoneNumber,
                SuccessCount = 1,
                Count = 0,
                TaskStatus = TaskStatusEnum.NeedNotHandle,
                ExecTime = DateTime.Now,
                CreateTime = DateTime.Now,
                UpdateTime = DateTime.Now,
                Desc = "目前无需执行"
            };
        }
        #endregion

        #region 任务解禁
        /// <summary>
        /// 获取一批需要解禁的任务
        /// </summary>
        /// <param name="mppicrID"></param>
        /// <param name="limit"></param>
        /// <returns></returns>
        public async Task<List<MpSendUserMsgTask>> GetListByNeedNotHandle(long mppicrID, int limit)
        {
            var filter = Filter.Where(x => x.MPPutInCouponRuleID == mppicrID && x.TaskStatus == TaskStatusEnum.NeedNotHandle);
            var projection = Projection.Include(x => x.ID);

            return await GetListAsync(filter, projection, limit: limit, readPreference: ReadPreference.PrimaryPreferred);
        }

        /// <summary>
        /// 根据ID解禁一批指定的任务（将任务状态从无须执行变更为待执行）
        /// </summary>
        /// <param name="ids"></param>
        /// <returns></returns>
        public async Task LifeBanByIds(IEnumerable<long> ids)
        {
            var filter = Filter.Where(x => ids.Contains(x.ID));
            var update = Update.Set(x => x.TaskStatus, TaskStatusEnum.Wait).Set(x => x.ExecTime, DateTime.Now).Set(x => x.UpdateTime, DateTime.Now);

            await UpdateManyAsync(filter, update, writeConcern: WriteConcern.Acknowledged);
        }
        #endregion
    }
}
