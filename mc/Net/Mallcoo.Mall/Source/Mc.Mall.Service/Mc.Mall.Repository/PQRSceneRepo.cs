using Mc.Mall.Entity;
using Mc.Mall.Enum;
using MongoDB.Driver;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Mall.Repository
{
    /// <summary>
    /// 带参二维码-场景
    /// </summary>
    public class PQRSceneRepo : MallSPBaseRepository_Mongo<PQRScene, string>
    {
        /// <summary>
        /// 获取带参二维码场景列表
        /// </summary>
        /// <param name="mallId"></param>
        /// <returns></returns>
        public async Task<List<PQRScene>> GetListAsync(long mallId, int pageIndex , int pageSize)
        {
            var filterList = new List<FilterDefinition<PQRScene>>() { Filter.Eq(t => t.MallID, mallId) };
            filterList.Add(Filter.Eq(t => t.Status, Status.Normal));

            var filter = Filter.And(filterList);
            SortDefinition<PQRScene> sort = Sort.Descending(t => t.ID);
            var result = await GetListAsync(filter, null,  sort, pageSize, (pageIndex - 1) * pageSize);

            return result;
        }

    }
}
