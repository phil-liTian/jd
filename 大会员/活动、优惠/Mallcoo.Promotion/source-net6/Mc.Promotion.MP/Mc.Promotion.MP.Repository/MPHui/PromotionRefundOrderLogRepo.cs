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
    /// 退款单日志
    /// </summary>
    public class PromotionRefundOrderLogRepo : MallSPBaseRepository_Mongo<PromotionRefundOrderLog, string>
    {
        public async Task<List<PromotionRefundOrderLog>> GetList(string refundOrderNo)
        {
            var list = await GetListAsync(o => o.RefundOrderNo == refundOrderNo);

            return list;
        }
    }
}
