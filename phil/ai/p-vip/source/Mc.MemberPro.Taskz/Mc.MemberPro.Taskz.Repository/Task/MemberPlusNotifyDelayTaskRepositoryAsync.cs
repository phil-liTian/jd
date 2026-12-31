using Mc.MemberPro.BaseRepository;
using Mc.MemberPro.Entity.Taskz;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using MongoDB.Driver;

namespace Mc.MemberPro.Taskz.Repository
{
    /// <summary>
    /// 付费会员延迟通知任务表 - 异步仓储
    /// </summary>
    public class MemberPlusNotifyDelayTaskRepositoryAsync : MemberPro_ExtBaseRepositoryAsync_Mongo<MemberPlusNotifyDelayTask, long>
    {
        #region 批量获取待处理的付费会员延迟通知任务
        /// <summary>
        /// 批量获取待处理的付费会员通知任务
        /// </summary>
        /// <param name="limit">每次获取条数</param>
        /// <returns></returns>
        public async Task<List<MemberPlusNotifyDelayTask>> GetListByWait(int limit)
        {
            var filter = Filter.Where(x => !x.IsSuccess && x.NotifyTime <= DateTime.Now);

            return await base.GetListAsync(filter, limit: limit);
        }
        #endregion

        /// <summary>
        /// 结束指定任务
        /// </summary>
        /// <param name="id">主键</param>
        /// <param name="desc">描述</param>
        /// <returns></returns>
        public async Task Finish(long id, string desc)
        {
            var filter = Filter.Where(x => x.ID == id);
            var update = Update.Set(x => x.IsSuccess, true).Set(x => x.Desc, desc).Set(x => x.UpdateTime, DateTime.Now);

            await UpdateOneAsync(filter, update);
        }

        /// <summary>
        /// 结束指定订单的任务
        /// </summary>
        /// <param name="orderId">订单ID</param>
        /// <param name="desc">描述</param>
        /// <returns></returns>
        public async Task FinishByOrder(long orderId, string desc)
        {
            var filter = Filter.Where(x => x.OrderID == orderId);
            var update = Update.Set(x => x.IsSuccess, true).Set(x => x.Desc, desc).Set(x => x.UpdateTime, DateTime.Now);

            await UpdateOneAsync(filter, update);
        }
    }
}
