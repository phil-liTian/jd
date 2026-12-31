using Mc.Tuan.BaseRepository;
using Mc.Tuan.Entity.TaskModel;
using Mc.Tuan.Util;

namespace Mc.Tuan.MP.Repository
{

    [DependencyIoc(typeof(GroupMsgTaskRepository))]
    public class GroupMsgTaskRepository : BaseRepository_Mongo<SendGroupMsgTask, String>
    {
        public Task UnabledByTuanId(IEnumerable<long> tuanIds)
        {
            var filter = Filter.And(Filter.In(nameof(SendGroupMsgTask.TuanId), tuanIds),
                Filter.Gt(nameof(SendGroupMsgTask.NextExeTime), DateTime.Now));
            var update = Update.Set(nameof(SendGroupMsgTask.Enabled), false);
            return base.UpdateManyAsync(filter, update);
        }
    }
}
