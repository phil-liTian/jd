using MallCoo.Framework.MongoDB;
using Mc.ClientUser.BaseRepository.Mongo;
using Mc.ClientUser.Entity.AliPay;
using System;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace Mc.ClientUser.Repository
{
    public class AliPayCardUpgradeLogRepo : ClientUserBaseRepository_Mongo<AliPayCardUpgradeLog, long>
    {
        public Task<List<AliPayCardUpgradeLog>> QueryPageAsync(long taskId, int pageIndex, int pageSize)
        {
            var skip = (Math.Max(pageIndex, 1) - 1) * pageSize;
            return GetListAsync(t => t.TaskID == taskId, null, t => t.CreateTime, SortType.Descending, pageSize, skip);
        }
    }
}
