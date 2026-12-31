using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Mc.Tuan.Entity.TaskModel;
using Mc.Tuan.Enum;

namespace Mc.Tuan.Repository.Abstract
{
    public interface IGroupMsgRepository
    {
        Task InsertMsgTask(SendGroupMsgTask task);
        Task UpdateEnabled(string id, bool enabled);
        Task<bool> Exists(string id);
        Task<List<SendGroupMsgTask>> GetPreTask(int pageSize);
        Task IncremCount(SendGroupMsgTask task, TaskState state = TaskState.Watting, string errMsg = "");
        Task CancelledSendTask(long tid, long uid);
    }
}
