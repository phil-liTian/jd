using Mc.PayCenter.Entity;
using System;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace Mc.PayCenter.Data.MongoRepositorys
{

    /// <summary>
    /// 支付单流水仓储
    /// </summary>
    public interface IPaymentOrderFlowRepository : IMongoRepository<PaymentOrderFlow, String>
    {
        /// <summary>
        /// 填充支付参数结果
        /// </summary>
        /// <param name="flow"></param>
        /// <returns></returns>
        Task FillPayParamsResult(PaymentOrderFlow flow);

        /// <summary>
        /// 根据支付订单号获取列表
        /// </summary>
        /// <param name="payOrderId"></param>
        /// <returns></returns>
        Task<List<PaymentOrderFlow>> GetListByPayOrderIds(List<string> payOrderIds);
    }
}
