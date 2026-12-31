using Mc.PayCenter.BaseRepository.Mongo;
using Mc.PayCenter.Data.MongoRepositorys;
using Mc.PayCenter.Entity;
using Mc.PayCenter.Util;
using MongoDB.Driver;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.PayCenter.Repository.Mongo
{
    /// <summary>
    /// 开票结果查询任务仓储
    /// </summary>
    [DependencyIoc(typeof(IInvoiceResultCheckTaskRepository))]
    public class InvoiceResultCheckTaskRepository : PayCenterBaseRepository<InvoiceResultCheckTask, string>, IInvoiceResultCheckTaskRepository
    {
        public Task<InvoiceResultCheckTask> GetOneTask(int timeOfLock)
        {
            var now = DateTime.Now;
            var lockTime = now.AddSeconds(timeOfLock);
            var filter = Filter.Lte(nameof(InvoiceResultCheckTask.NextExeTime), DateTime.Now);
            filter = Filter.And(filter, Filter.Or(
                Filter.Eq(nameof(InvoiceResultCheckTask.Locked), false),
                Filter.Lte(nameof(InvoiceResultCheckTask.LockedTime), now),
                Filter.Eq<bool?>(nameof(InvoiceResultCheckTask.Locked), null),
                Filter.Eq<DateTime?>(nameof(InvoiceResultCheckTask.LockedTime), null)
                ));
            var update = Update.Set(nameof(InvoiceResultCheckTask.LockedTime), lockTime).Set(nameof(InvoiceResultCheckTask.Locked), true);
            return FindOneAndUpdateAsync(filter, update);
        }
    }
}
