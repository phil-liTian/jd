using Mc.Mall.Entity;
using Mc.Promotion.BaseRepository;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Promotion.MP.Repository
{
    /// <summary>
    /// 订单日志
    /// </summary>
    public class PromotionOrderLogRepo : MallSPBaseRepository_Mongo<PromotionOrderLog, string>
    {
        public async Task<List<PromotionOrderLog>> GetList(string orderNo)
        {
            var filter = Filter.Eq(x => x.OrderNo, orderNo);
            var list = await GetListAsync(filter: filter, sort: Sort.Ascending(x => x.ID));

            return list;
        }
    }
}
