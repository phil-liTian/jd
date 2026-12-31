using MallCoo.Framework.MongoDB;
using Mc.ClientUser.BaseRepository.Mongo;
using Mc.ClientUser.Entity.AliPay;
using System;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace Mc.ClientUser.Repository
{
    public class AliPayCardConfigChangeLogRepo : ClientUserBaseRepository_Mongo<AliPayCardConfigChangeLog, long>
    {
        public Task<List<AliPayCardConfigChangeLog>> QueryPageAsync(long mallId, int pageIndex, int pageSize)
        {
            var skip = (Math.Max(pageIndex, 1) - 1) * pageSize;
            return GetListAsync(t => t.MallID == mallId, null, t => t.CreateTime, SortType.Descending, pageSize, skip);
        }
    }
}
