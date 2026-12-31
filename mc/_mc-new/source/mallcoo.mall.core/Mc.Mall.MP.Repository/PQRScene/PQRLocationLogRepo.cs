using Mc.Mall.Entity;
using MongoDB.Driver;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Mall.MP.Repository
{
    /// <summary>
    /// 投放点变更记录仓储
    /// </summary>
    public class PQRLocationLogRepo : MallSPBaseRepository_Mongo<PQRLocationLog, string>
    {
        public async Task<List<PQRLocationLog>> GetList(long mallId, string sceneID, string keyword, int pageIndex = 1, int pageSize = 10)
        {
            var filter = GetFilter(mallId, sceneID, keyword);

            return await GetListAsync(filter, null, Sort.Descending(t => t.UpdateTime), pageSize, (pageIndex - 1) * pageSize);
        }

        public async Task<long> GetCount(long mallId, string sceneID, string keyword)
        {
            var filter = GetFilter(mallId, sceneID, keyword);

            var count = await CountAsync(filter);
            return count;
        }

        private FilterDefinition<PQRLocationLog> GetFilter(long mallId, string sceneID, string keyword)
        {
            var filter = Filter.And(Filter.Eq(nameof(PQRLocationLog.MallID), mallId), Filter.Eq(nameof(PQRLocationLog.SceneID), sceneID));
            return filter;
        }
    }
}
