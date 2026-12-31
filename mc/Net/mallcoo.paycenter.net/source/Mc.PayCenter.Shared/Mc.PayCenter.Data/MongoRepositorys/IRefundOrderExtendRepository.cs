using Mc.PayCenter.Entity;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.PayCenter.Data.MongoRepositorys
{
    public interface IRefundOrderExtendRepository : IMongoRepository<RefundOrderExtend, long>
    {
        /// <summary>
        /// 获取退单扩展内容
        /// </summary>
        /// <param name="refundOrderId"></param>
        /// <returns></returns>
        Task<RefundOrderExtend> GetRefundOrderExtend(string refundOrderId, long MallId);
    }
}
