using Mc.Gift.BaseRepository.Mongo;
using Mc.Gift.Entity;
using MongoDB.Driver;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Gift.MP.Repository
{
    public class MallShopRelationRepo : GiftBaseRepository_Mongo<MallShopRelation, string>
    {
        public async Task<List<MallShopRelation>> getList(int pageIndex, int pageSize)
        {
            List<FilterDefinition<MallShopRelation>> filterList = new List<FilterDefinition<MallShopRelation>>();
            var filter = Filter.And(filterList);
            return await GetListAsync(filter, limit: pageSize, skip: (pageIndex - 1) * pageSize);
        }
    }
}
