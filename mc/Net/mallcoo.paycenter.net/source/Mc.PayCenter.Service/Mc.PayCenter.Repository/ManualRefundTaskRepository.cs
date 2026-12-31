using MallCoo.Framework.MongoDB;
using Mc.PayCenter.BaseRepository.Mongo;
using Mc.PayCenter.Data.MongoRepositorys;
using Mc.PayCenter.Entity.TaskModel;
using Mc.PayCenter.Enum;
using Mc.PayCenter.Util;
using MongoDB.Driver;

namespace Mc.PayCenter.Repository
{
    [DependencyIoc(typeof(IManualRefundTaskRepository))]
    public class ManualRefundTaskRepository: PayCenterBaseRepository<ManualRefundTask,String>,IManualRefundTaskRepository
    {
        public async Task<List<ManualRefundTask>> GetNotifyTask()
        {
            return await GetListAsync(a => a.State == NotifyState.Watting && a.NextNotifyTime < DateTime.Now,null,a=>a.ID,SortType.Ascending,1000);
        }

        public async Task CompletedTasks(IEnumerable<string> ids)
        {
            var filter = Filter.In(nameof(ManualRefundTask.ID), ids);
            await UpdateManyAsync(filter, Update.Set(a => a.State, NotifyState.Success));
        }

        public async Task FailedTasks(IEnumerable<string> ids, string reson)
        {
            var filter = Filter.In(nameof(ManualRefundTask.ID), ids);
            await UpdateManyAsync(filter, Update.Set(a => a.State, NotifyState.OutOfRetryCount).Set(a=>a.Remark,reson));
        }
    }
}
