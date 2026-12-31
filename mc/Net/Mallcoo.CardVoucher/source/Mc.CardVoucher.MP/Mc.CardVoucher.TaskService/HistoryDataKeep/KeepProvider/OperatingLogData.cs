using Mc.CardVoucher.Entity;
using Mc.CardVoucher.MP.Repository.Log;
using MongoDB.Repository;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.CardVoucher.TaskService.HistoryDataKeep.KeepProvider
{
    /// <summary>
    /// OperatingLog表
    /// </summary>
    internal class OperatingLogData : KeepBase, IKeep<OperatingLog>
    {

        #region RepositoryInit
        /// <summary>
        /// 券过期后通知相关业务系统任务 - 异步仓储
        /// </summary>
        private readonly OperatingLogRepositoryAsync olRepAsync = RepositoryContainer.Resolve<OperatingLogRepositoryAsync>();
        #endregion

        async Task<List<OperatingLog>> IKeep<OperatingLog>.GetList()
        {
            throw new Exception();
        }

        async Task IKeep<OperatingLog>.Keep(List<OperatingLog> list)
        {
            throw new Exception();
        }

        async Task IKeep<OperatingLog>.Remove(List<OperatingLog> list)
        {
            throw new Exception();
        }

        async Task IKeep.Doit()
        {
            //只保留最近6个月的数据
            await olRepAsync.DeleteManyAsync(x => x.OperatingTime <= DateTime.Now.AddMonths(-6));
        }
    }
}
