using Mc.Mall.Entity;
using MongoDB.Driver;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;


/****************************************************************

*   作者：景江涛
*   创建时间：2018/4/28 18:43:13
*   描述说明：
*
*   修改历史：
*

*****************************************************************/

namespace Mc.Mall.MP.Repository
{
    public  class MapFacilityRepo : MallSPBaseRepository_Mongo<MapFacility, long>
    {

        public async Task<int> GetMaxSort()
        {
            List<FilterDefinition<MapFacility>> filterList = new List<FilterDefinition<MapFacility>>();
            filterList.Add(Filter.Gte(x =>x.MallID,0));
            filterList.Add(Filter.Gte(x => x.IsDefault, false));
            var filter = Filter.And(filterList);
            var d= await GetListAsync(filter, null, Sort.Descending(t => t.SortNum), 1);

            if (d == null || d.Count <= 0)
            {
                return 1;
            }
            return d.FirstOrDefault().SortNum;
        }

        public async Task<List<MapFacility>> GetByMallId(long mallId=0)
        {

            List<FilterDefinition<MapFacility>> filterList = new List<FilterDefinition<MapFacility>>();

            filterList.Add(Filter.Eq(x => x.MallID, mallId));


            var filter = Filter.And(filterList);
            var d = await GetListAsync(filter, null, Sort.Ascending(t => t.SortNum));

            return d;

        }
    }
}
