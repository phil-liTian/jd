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
    /// 付费会员发送消息任务表 - 异步仓储
    /// </summary>
    public class MemberPlusMessageTaskRepositoryAsync : MemberPro_ExtBaseRepositoryAsync_Mongo<MemberPlusMessageTask, string>
    {
        /// <summary>
        /// 获取付费会员通知任务表中所有不重复的MallID
        /// </summary>
        /// <returns></returns>
        public async Task<List<long>> GetAllMallID()
        {
            return await base.DistinctAsync<long>(x => x.MallID, null);
        }

        /// <summary>
        /// 批量获取付费会员集合在今天所有的推送记录集合
        /// </summary>
        /// <param name="mallID">商场ID</param>
        /// <param name="memberPlusIDs">付费会员ID集合</param>
        /// <returns></returns>
        public async Task<List<MemberPlusMessageTask>> GetListByMPlusIDAndDay(long mallID, IEnumerable<long> memberPlusIDs)
        {
            var startTime = Convert.ToDateTime(DateTime.Now.ToString("yyyy-MM-dd 00:00:01"));
            var endTime = Convert.ToDateTime(DateTime.Now.ToString("yyyy-MM-dd 23:59:59"));
            return await base.GetListAsync(x => x.MallID == mallID && memberPlusIDs.Contains(x.MemberPlusID) && x.OperateType == Enum.MemberPlusOperateType.BeAboutToExpire
            && x.CreateTime >= startTime && x.CreateTime <= endTime, readPreference: ReadPreference.PrimaryPreferred);
        }

        #region 批量增加等待处理的任务
        /// <summary>
        /// 批量增加等待处理的任务
        /// </summary>
        /// <param name="memberPlusMessageTaskList">付费会员消息通知任务实体集合</param>
        /// <returns></returns>
        public async Task AddBatch(IEnumerable<MemberPlusMessageTask> memberPlusMessageTaskList)
        {
            await base.InsertBatchAsync(memberPlusMessageTaskList);
        }
        #endregion

        #region 批量获取待处理的付费会员通知任务
        /// <summary>
        /// 批量获取待处理的付费会员通知任务
        /// </summary>
        /// <param name="limit">每次获取条数</param>
        /// <param name="executeCount">重试次数</param>
        /// <param name="id">主键ID</param>
        /// <returns></returns>
        public async Task<List<MemberPlusMessageTask>> GetListByWait(List<long> mallIDList, int limit, int executeCount)
        {
            //任务重试间隔（单位：分钟）
            var retryMinutes = 10;
            return await base.GetListAsync(x => mallIDList.Contains(x.MallID) && x.ExcuteCount < executeCount && !x.IsSuccess
            && x.UpdateTime <= DateTime.Now.AddMinutes(-retryMinutes), readPreference: ReadPreference.PrimaryPreferred);
        }
        #endregion

        #region 完成任务
        /// <summary>
        /// 完成任务
        /// </summary>
        /// <param name="entity">付费会员通知任务实体</param>
        /// <returns></returns>
        public async Task FinishTask(MemberPlusMessageTask entity)
        {
            await base.UpdateOneAsync(x => x.ID == entity.ID
            , u => u.Set(m => m.IsSuccess, entity.IsSuccess).Set(m => m.Response, entity.Response)
            .Set(m => m.ExcuteCount, entity.ExcuteCount).Set(m => m.UpdateTime, entity.UpdateTime));
        }
        #endregion
    }
}
