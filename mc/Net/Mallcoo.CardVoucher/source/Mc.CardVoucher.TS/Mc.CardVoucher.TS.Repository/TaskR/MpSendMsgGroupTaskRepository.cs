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
    /// 后台发券结束后的给用户发送消息聚合任务表 仓储
    /// </summary>
    public class MpSendMsgGroupTaskRepository : Ext_CardVoucherBaseRepositoryAsync_Mongo<MpSendMsgGroupTask, long>
    {
        /// <summary>
        /// 需要处理的任务状态
        /// </summary>
        private List<TaskStatusEnum> needHandleTaskStatusList = new List<TaskStatusEnum>() { TaskStatusEnum.Wait, TaskStatusEnum.Fail };

        /// <summary>
        /// 添加一条数据
        /// </summary>
        /// <param name="mallID"></param>
        /// <param name="mppicrID"></param>
        /// <returns></returns>
        public async Task Add(long mallID, long mppicrID)
        {
            MpSendMsgGroupTask entity = new MpSendMsgGroupTask()
            {
                MallID = mallID,
                MPPutInCouponRuleID = mppicrID,
                TaskStatus = TaskStatusEnum.Wait,
                Count = 0,
                ExecTime = DateTime.Now,
                CreateTime = DateTime.Now,
                UpdateTime = DateTime.Now
            };

            await base.InsertAsync(entity);
        }

        /// <summary>
        /// 获取一条待处理任务
        /// </summary>
        /// <param name="maxCount"></param>
        /// <returns></returns>
        public async Task<MpSendMsgGroupTask> GetWait(int maxCount)
        {
            //只获取最近3天的需要处理的任务
            var filter = Filter.Where(x => needHandleTaskStatusList.Contains(x.TaskStatus) && x.Count < maxCount && x.ExecTime <= DateTime.Now
            && x.CreateTime >= DateTime.Now.AddDays(-3));

            var update = Update.Inc(x => x.Count, 1).Set(x => x.ExecTime, DateTime.Now.AddMinutes(2))
                .Set(x => x.Desc, "任务执行中").Set(x => x.UpdateTime, DateTime.Now);

            return await base.FindOneAndUpdateAsync(filter, update);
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
            var update = Update.Set(x => x.TaskStatus, taskStatus).Set(x => x.Desc, desc).Set(x => x.UpdateTime, DateTime.Now);
            if (execTime.HasValue)
            {
                update = update.Set(x => x.ExecTime, execTime);
            }

            await UpdateOneAsync(filter, update);
        }
    }
}
