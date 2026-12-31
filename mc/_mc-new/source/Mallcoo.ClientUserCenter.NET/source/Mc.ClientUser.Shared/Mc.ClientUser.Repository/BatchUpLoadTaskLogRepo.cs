using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Mc.ClientUser.BaseRepository.Mongo;
using Mc.ClientUser.Entity.Task;

namespace Mc.ClientUser.Repository
{
    /// <summary>
    /// 批量上传异步任务Task日志仓储
    /// </summary>
    public class BatchUpLoadTaskLogRepo: BaseRepository.Mongo.ClientUserBaseRepository_Mongo<BatchUploadTaskLog, long>
    {
    }
}
