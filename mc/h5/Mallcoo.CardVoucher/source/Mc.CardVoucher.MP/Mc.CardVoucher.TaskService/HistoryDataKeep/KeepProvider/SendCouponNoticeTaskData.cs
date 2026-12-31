using Mc.CardVoucher.Entity;
using Mc.CardVoucher.Entity.Keep;
using Mc.CardVoucher.MP.Repository;
using Mc.CardVoucher.MP.Repository.Keep;
using Mc.Util;
using MongoDB.Repository;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.CardVoucher.TaskService.HistoryDataKeep.KeepProvider
{
    /// <summary>
    /// SendCouponNoticeTask表
    /// </summary>
    internal class SendCouponNoticeTaskData : KeepBase, IKeep<SendCouponNoticeTask>
    {

        #region RepositoryInit
        /// <summary>
        /// 领券通知任务 - 异步仓储
        /// </summary>
        private readonly SendCouponNoticeTaskRepositoryAsync scntRepAsync = RepositoryContainer.Resolve<SendCouponNoticeTaskRepositoryAsync>();
        #endregion

        async Task<List<SendCouponNoticeTask>> IKeep<SendCouponNoticeTask>.GetList()
        {
            //已执行完毕 或者创建超过 10 天的任务
            var nowTime = DateTime.Now;
            var list = await scntRepAsync.GetListAsync(x => x.IsProcess || x.CreateTime <= nowTime.AddDays(-10), limit: MaxCount);
            return list;
        }

        async Task IKeep<SendCouponNoticeTask>.Keep(List<SendCouponNoticeTask> list)
        {
            throw new Exception();
        }

        async Task IKeep<SendCouponNoticeTask>.Remove(List<SendCouponNoticeTask> list)
        {
            var ids = list.Select(x => x.ID);
            await scntRepAsync.DeleteManyAsync(x => ids.Contains(x.ID));
        }

        async Task IKeep.Doit()
        {
            var k = (this as IKeep<SendCouponNoticeTask>);
            var list = await k.GetList();
            if (list == null || !list.Any())
            {
                return;
            }
            //不需要留存了，直接删除
            await k.Remove(list);
        }
    }
}
