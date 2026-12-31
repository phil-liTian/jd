using Mc.Mall.Entity;
using MongoDB.Driver;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Mall.Repository
{
    /// <summary>
    /// 地图-公共设施
    /// </summary>
    public class MapFacilityRepo : MallSPBaseRepository_Mongo<MapFacility, long>
    {

        public async Task<List<MapFacility>> GetList(long mallID, bool isDefault=false)
        {
            var filter = GetFilter(mallID, isDefault);
            var sort = Sort.Ascending(o => o.SortNum);
            var list = await GetListAsync(filter: filter, sort: sort);

            return list;
        }

        private FilterDefinition<MapFacility> GetFilter(long mallID, bool isDefault)
        {
            var filterList = new List<FilterDefinition<MapFacility>>() { Filter.Eq(x => x.MallID, mallID) };
            if (isDefault == true)
            {
                filterList.Add(Filter.Eq(x => x.IsDefault, isDefault));
            }

            var filter = Filter.And(filterList);

            return filter;
        }

    }
}
