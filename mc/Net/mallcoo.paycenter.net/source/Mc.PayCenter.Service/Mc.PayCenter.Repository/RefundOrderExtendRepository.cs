using Mc.PayCenter.BaseRepository.Mongo;
using Mc.PayCenter.Data.MongoRepositorys;
using Mc.PayCenter.Entity;
using Mc.PayCenter.Util;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.PayCenter.Repository
{
    /// <summary>
    /// 退款订单扩展表
    /// </summary>
    [DependencyIoc(typeof(IRefundOrderExtendRepository))]
    public class RefundOrderExtendRepository : PayCenterBaseRepository<RefundOrderExtend, long>, IRefundOrderExtendRepository
    {
        /// <summary>
        /// 获取退单扩展内容
        /// </summary>
        /// <param name="refundOrderId"></param>
        /// <returns></returns>
        public async Task<RefundOrderExtend> GetRefundOrderExtend(string refundOrderId, long MallId)
        {
            var filter = Filter.Eq(nameof(RefundOrderExtend.RefundOrderId), refundOrderId)
                   & Filter.Eq(nameof(RefundOrderExtend.MallId), MallId);
            return await this.GetAsync(filter);
        }
    }
}
