using Mc.PayCenter.BaseRepository.Mongo;
using Mc.PayCenter.Data.MongoRepositorys.Sharing;
using Mc.PayCenter.Entity.Sharing;
using Mc.PayCenter.Util;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.PayCenter.Repository.Mongo.Sharing
{
    [DependencyIoc(typeof(ISharingCompleteNotifyTaskRepository))]
    public class SharingCompleteNotifyTaskRepository : PayCenterBaseRepository<SharingCompleteNotifyTask, string>, ISharingCompleteNotifyTaskRepository
    {
    }
}
