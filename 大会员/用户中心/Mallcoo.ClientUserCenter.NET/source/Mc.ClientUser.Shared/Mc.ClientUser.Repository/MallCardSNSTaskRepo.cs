

using Mc.ClientUser.BaseRepository.Mongo;
using Mc.ClientUser.Entity;
using Mc.ClientUser.Entity.CRMSync;
using Mc.ClientUser.Entity.Task;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.ClientUser.Repository
{
    public class MallCardSNSTaskRepo : BaseRepository.Mongo.ClientUserConsumeBaseRepository_Mongo<MallCardSNSTask, long>
    {
        public Task<MallCardSNSTask> GetPendingAliPayMigrationAsync(long mallId, long snsId, string templateId, long taskId)
            => GetAsync(t => t.MallID == mallId && t.MallCardSNSID == snsId
                && t.AliPayMigrationTaskID == taskId && t.AliPayTargetTemplateID == templateId
                && t.SyncState == Mc.ClientUser.Enum.SyncState.Processing,
                readPreference: MongoDB.Driver.ReadPreference.Primary);
    }
}
