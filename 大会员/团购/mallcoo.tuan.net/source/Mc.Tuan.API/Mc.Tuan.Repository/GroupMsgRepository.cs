using Mc.Tuan.BaseRepository;
using Mc.Tuan.Entity.TaskModel;
using Mc.Tuan.Enum;
using Mc.Tuan.Repository.Abstract;
using Mc.Tuan.Util;

namespace Mc.Tuan.Repository
{
    [DependencyIoc(typeof(IGroupMsgRepository))]
    public class GroupMsgRepository: BaseRepository_Mongo<SendGroupMsgTask,String>,IGroupMsgRepository
    {
        public Task InsertMsgTask(SendGroupMsgTask task)
        {
            return base.UpdateOneAsync(a => a.ID == task.ID&&a.State==TaskState.Watting, task, true);
        }

        public Task CancelledSendTask(long tid, long uid)
        {
            var filter = Filter.And(Filter.Eq(nameof(SendGroupMsgTask.TuanId), tid),
                Filter.Eq(nameof(SendGroupMsgTask.UserId), uid),Filter.Eq(nameof(SendGroupMsgTask.State),TaskState.Watting));
            var update = Update.Set(nameof(SendGroupMsgTask.Enabled), false);
            return UpdateManyAsync(filter, update);
        }

        public Task UpdateEnabled(string id, bool enabled)
        {
            return base.UpdateOneAsync(a => a.ID == id&&a.State==TaskState.Watting, a => a.Set(t => t.Enabled, enabled));
        }

        public Task<bool> Exists(string id)
        {
            return base.ExistsAsync(a => a.ID == id&&a.Enabled);
        }

        public Task<List<SendGroupMsgTask>> GetPreTask(int pageSize)
        {
            var filter = Filter.And(Filter.Gt(nameof(SendGroupMsgTask.NextExeTime), DateTime.Now.AddHours(-1)),
                Filter.Lt(nameof(SendGroupMsgTask.NextExeTime), DateTime.Now),
                Filter.Eq(nameof(SendGroupMsgTask.State),TaskState.Watting),
                Filter.Eq(nameof(SendGroupMsgTask.Enabled),true));
            var sort = Sort.Ascending(nameof(SendGroupMsgTask.NextExeTime));
            return GetListAsync(filter, null, sort, pageSize);
        }

        public Task IncremCount(SendGroupMsgTask task,TaskState state=TaskState.Watting,string errMsg="")
        {
            task.RetryCount++;
            task.State = state;
            if (state != TaskState.Success)
            {
                task.Interval = task.Interval * 2 > 3600 ? 3600 : task.Interval * 2;
                if(!string.IsNullOrWhiteSpace(errMsg))
                task.ErrMsg += errMsg+"\r\n";
                task.NextExeTime = DateTime.Now.AddSeconds(task.Interval);
                if (task.RetryCount > 5)
                    task.State = TaskState.OutOfRetry;
            }
            return base.UpdateOneAsync(a => a.ID == task.ID, task);
        }
    }
}
