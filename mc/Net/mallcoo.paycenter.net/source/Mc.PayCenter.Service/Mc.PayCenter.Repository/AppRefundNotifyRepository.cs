using Mc.PayCenter.BaseRepository.Mongo;
using Mc.PayCenter.Data.MongoRepositorys;
using Mc.PayCenter.Entity.TaskModel;
using Mc.PayCenter.Enum;
using Mc.PayCenter.Util;
using MongoDB.Driver;

namespace Mc.PayCenter.Repository
{
    [DependencyIoc(typeof(IAppRefundNotifyTaskRepository))]
    public class AppRefundNotifyRepository: PayCenterBaseRepository<AppRefundNotifyTaskModel,String>,IAppRefundNotifyTaskRepository
    {
        public async Task<List<AppRefundNotifyTaskModel>> GetWaitingTask(int pageSize,string lastId)
        {
            var filter = Filter.Eq(nameof(AppRefundNotifyTaskModel.State), NotifyState.Watting);
            filter = Filter.And(Filter.Gt(nameof(AppRefundNotifyTaskModel.ID), lastId),
                Filter.Lt(nameof(AppRefundNotifyTaskModel.NextNotifyTime),DateTime.Now),
                Filter.Gt(nameof(AppRefundNotifyTaskModel.NextNotifyTime),DateTime.Now.AddHours(-1)),
                filter);
            var sort = Sort.Ascending(nameof(AppRefundNotifyTaskModel.ID));
            return await GetListAsync(filter,null,sort,pageSize);
        }

        public async Task<List<AppRefundNotifyTaskModel>> GetTaskByRefundNo(string refundNo)
        {
            var filter = Filter.Eq(nameof(AppRefundNotifyTaskModel.RefundNo), refundNo);
            return await GetListAsync(filter);
        }

        public Task<AppRefundNotifyTaskModel> GetOneJob(int timeOfLock)
        {
            var now = DateTime.Now;
            var lockTime = now.AddSeconds(timeOfLock);
            var filter = Filter.Lte(nameof(AppRefundNotifyTaskModel.NextNotifyTime), DateTime.Now);
            filter = Filter.And(filter, Filter.Or(
                Filter.Eq(nameof(AppRefundNotifyTaskModel.Locked), false),
                Filter.Lte(nameof(AppRefundNotifyTaskModel.LockedTime), now),
                Filter.Eq<bool?>(nameof(AppRefundNotifyTaskModel.Locked), null),
                Filter.Eq<DateTime?>(nameof(AppRefundNotifyTaskModel.LockedTime), null)
                ));
            var update = Update.Set(nameof(AppRefundNotifyTaskModel.LockedTime), lockTime).Set(nameof(AppRefundNotifyTaskModel.Locked), true);
            return FindOneAndUpdateAsync(filter, update);
        }
    }
}
