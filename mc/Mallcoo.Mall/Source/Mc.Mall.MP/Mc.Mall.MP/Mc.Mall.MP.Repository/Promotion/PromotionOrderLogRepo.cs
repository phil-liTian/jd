using Mc.Mall.Entity;
using Mc.Mall.Enum;
using MongoDB.Driver;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Mall.MP.Repository
{
    public class PromotionOrderLogRepo : MallSPBaseRepository_Mongo<PromotionOrderLog, string>
    {

        public async Task<List<PromotionOrderLog>> GetList(string orderNo)
        {
            var filter = Filter.Eq(x => x.OrderNo,orderNo);
            var list = await GetListAsync(filter: filter, sort: Sort.Ascending(x => x.ID));

            return list;
        }


    }
}
