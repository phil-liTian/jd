using Mc.PayCenter.Protocol;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.PayCenter.IService
{
    /// <summary>
    /// 
    /// </summary>
    public interface IInvoiceService
    {
        /// <summary>
        /// 查询商户手续费
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        Task<PayResponse<ShopChargeInfoQueryResult>> ShopInvoiceInfoQuery(ShopChargeInfoRequest request);


        /// <summary>
        /// 创建开票单
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        Task<PayResponse<CreateInvoiceOrderResult>> CreateInvoiceOrder(CreateInvoiceOrderRequest request);
    }
}
