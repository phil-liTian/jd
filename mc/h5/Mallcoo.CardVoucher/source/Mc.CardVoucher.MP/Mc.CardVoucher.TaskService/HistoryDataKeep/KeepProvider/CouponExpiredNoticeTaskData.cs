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
    /// CouponExpiredNoticeTask表
    /// </summary>
    internal class CouponExpiredNoticeTaskData : KeepBase, IKeep<CouponExpiredNoticeTask>
    {
        #region RepositoryInit
        /// <summary>
        /// 过期券通知任务 - 异步仓储
        /// </summary>
        private readonly CouponExpiredNoticeTaskRepositoryAsync centRepAsync = RepositoryContainer.Resolve<CouponExpiredNoticeTaskRepositoryAsync>();
        #endregion

        async Task<List<CouponExpiredNoticeTask>> IKeep<CouponExpiredNoticeTask>.GetList()
        {
            DateTime nowTime = DateTime.Now;
            //已执行完毕 或者创建超过 10 天的任务
            return await centRepAsync.GetListAsync(x => x.IsProcess || x.CreateTime <= nowTime.AddDays(-10), limit: MaxCount);
        }

        async Task IKeep<CouponExpiredNoticeTask>.Keep(List<CouponExpiredNoticeTask> list)
        {
            throw new Exception();
        }

        async Task IKeep<CouponExpiredNoticeTask>.Remove(List<CouponExpiredNoticeTask> list)
        {
            var ids = list.Select(x => x.ID);
            await centRepAsync.DeleteManyAsync(x => ids.Contains(x.ID));
        }

        async Task IKeep.Doit()
        {
            var k = (this as IKeep<CouponExpiredNoticeTask>);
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
