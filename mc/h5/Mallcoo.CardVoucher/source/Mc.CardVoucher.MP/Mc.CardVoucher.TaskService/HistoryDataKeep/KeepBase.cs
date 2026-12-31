using Mc.CardVoucher.Entity.Log;
using Mc.CardVoucher.MP.Repository.Log;
using MongoDB.Repository;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.CardVoucher.TaskService.HistoryDataKeep
{
    /// <summary>
    /// 留存历史数据 基础
    /// </summary>
    internal class KeepBase
    {
        #region RepositoryInit
        /// <summary>
        /// 券过期后通知相关业务系统任务 - 异步仓储
        /// </summary>
        private KeepLogRepositoryAsync klRepAsync = RepositoryContainer.Resolve<KeepLogRepositoryAsync>();
        #endregion

        /// <summary>
        /// 每次获取的最大数据条数20000
        /// </summary>
        internal readonly int MaxCount = 20000;

        /// <summary>
        /// 新增操作日志
        /// </summary>
        /// <param name="traceID">追踪ID</param>
        /// <param name="operationCount">本次操作的数据量</param>
        /// <param name="desc">本次操作描述</param>
        /// <returns></returns>
        internal async Task Log<T>(string traceID, int operationCount = 0, string desc = "")
        {
            KeepLog entity = new KeepLog()
            {
                TraceID = traceID,
                TableName = typeof(T).Name,
                OperationCount = operationCount,
                Desc = desc
            };
            await klRepAsync.InsertAsync(entity);
        }
    }
}
