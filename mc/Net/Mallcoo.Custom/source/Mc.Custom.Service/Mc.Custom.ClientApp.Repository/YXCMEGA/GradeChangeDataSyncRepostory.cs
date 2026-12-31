using Mc.Custom.BaseRepository.Mongo;
using Mc.Custom.Entity.YXCMEGA;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Custom.ClientApp.Repository.YXCMEGA
{
    public class GradeChangeDataSyncRepostory : CustomBaseRepository_Mongo<GradeChangeDataSync, string>
    {
        public async Task CreateSyncLog(GradeChangeDataSync syncLog)
        {
            syncLog.SyncDatetime = DateTime.Now;
            await InsertAsync(syncLog);
        }
    }
}
