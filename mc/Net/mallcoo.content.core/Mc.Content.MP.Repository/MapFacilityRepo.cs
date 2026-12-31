using Mc.Content.BaseRepository.Mongo;
using Mc.Mall.Entity;
using System;
using System.Collections.Generic;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Content.MP.Repository
{
    /// <summary>
    /// 自己配置的公共设施
    /// </summary>
    public class MapFacilityRepo : MallSPBaseRepository_Mongo<Mc.Mall.Entity.MapFacility, long>
    {
        /// <summary>
        /// 查询商场配置的公共设施
        /// </summary>
        /// <param name="mallId"></param>
        /// <returns></returns>
        public async Task<List<MapFacility>> GetByMallId(long mallId)
        {
            var filter = Filter.Eq(x => x.MallID, mallId);
            var sort = Sort.Ascending(x => x.SortNum);
            return await base.GetListAsync(filter: filter, sort: sort);
        }
    }
}
