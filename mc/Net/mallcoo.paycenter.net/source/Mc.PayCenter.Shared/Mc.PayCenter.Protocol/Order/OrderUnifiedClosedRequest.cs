using Raven.Rpc.IContractModel;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.PayCenter.Protocol
{
    /// <summary>
    /// 订单统一关闭请求参数
    /// </summary>
    public class OrderUnifiedClosedRequest : RequestModel, ISearchKey
    {
        /// <summary>
        /// 支付单ID
        /// </summary>
        public string OrderId { get; set; }
        /// <summary>
        /// 商场Id
        /// </summary>
        public long MallId { get; set; }
        /// <summary>
        /// tracing关键字
        /// </summary>
        /// <returns></returns>
        public string GetSearchKey()
        {
            return OrderId;
        }
    }
}
