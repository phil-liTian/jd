using Mc.MemberPro.BaseRepository;
using Mc.MemberPro.Entity;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using MongoDB.Driver;

namespace Mc.MemberPro.Taskz.Repository
{
    /// <summary>
    /// 付费会员通知任务表 - 异步仓储
    /// </summary>
    public class MemberPlusNotifyTaskRepositoryAsync : MemberPro_ExtBaseRepositoryAsync_Mongo<MemberPlusNotifyTask, long>
    {

        #region 增加付费会员通知任务
        /// <summary>
        /// 批量增加付费会员通知任务
        /// </summary>
        /// <param name="memberPlusNotifyTaskList">付费会员通知任务实体集合</param>
        /// <returns></returns>
        public async Task AddBatch(List<MemberPlusNotifyTask> memberPlusNotifyTaskList)
        {
            await base.InsertBatchAsync(memberPlusNotifyTaskList);
        }

        /// <summary>
        /// 增加付费会员通知任务
        /// </summary>
        /// <param name="entity"></param>
        /// <returns></returns>
        public async Task Add(MemberPlusNotifyTask entity)
        {
            await InsertAsync(entity);
        }
        #endregion

        #region 批量获取待处理的付费会员通知任务
        /// <summary>
        /// 批量获取待处理的付费会员通知任务
        /// </summary>
        /// <param name="limit">每次获取条数</param>
        /// <param name="executeCount">重试次数</param>
        /// <returns></returns>
        public async Task<List<MemberPlusNotifyTask>> GetListByWait(int limit, int executeCount)
        {
            //任务重试间隔（单位：分钟）,获取最近 1 天的需处理任务
            var retryMinutes = 2;
            var filter = Filter.Where(x => x.ExcuteCount < executeCount && !x.IsSuccess && x.UpdateTime <= DateTime.Now.AddMinutes(-retryMinutes)
            && x.CreateTime >= DateTime.Now.AddDays(-1));

            return await base.GetListAsync(filter, limit: limit);
        }
        #endregion

        #region 完成任务
        /// <summary>
        /// 完成任务
        /// </summary>
        /// <param name="entity">付费会员通知任务实体</param>
        /// <returns></returns>
        public async Task FinishTask(MemberPlusNotifyTask entity)
        {
            await base.UpdateOneAsync(x => x.ID == entity.ID
            , u => u.Set(m => m.IsSuccess, entity.IsSuccess).Set(m => m.Request, entity.Request).Set(m => m.Response, entity.Response)
            .Set(m => m.ExcuteCount, entity.ExcuteCount).Set(m => m.UpdateTime, entity.UpdateTime));
        }
        #endregion
    }
}
