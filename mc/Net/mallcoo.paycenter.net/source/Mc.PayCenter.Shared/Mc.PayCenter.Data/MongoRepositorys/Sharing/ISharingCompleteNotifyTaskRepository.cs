using Mc.PayCenter.Entity.Sharing;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.PayCenter.Data.MongoRepositorys.Sharing
{
    /// <summary>
    /// 分账完成通知任务
    /// </summary>
    public interface ISharingCompleteNotifyTaskRepository : IMongoRepository<SharingCompleteNotifyTask, String>
    {
    }
}
