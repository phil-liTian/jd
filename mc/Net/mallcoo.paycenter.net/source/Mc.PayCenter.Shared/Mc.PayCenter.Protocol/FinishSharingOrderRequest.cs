using Raven.Rpc.IContractModel;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.PayCenter.Protocol
{
    /// <summary>
    /// 完结分账请求
    /// </summary>
    public class FinishSharingOrderRequest : RequestModel, ISearchKey
    {
        /// <summary>
        /// 业务订单号(商户维度订单号)
        /// </summary>
        public string OrderNo { get; set; }

        /// <summary>
        /// 支付中心订单号
        /// </summary>
        public string OrderId { get; set; }

        /// <summary>
        /// 分账完结描述
        /// </summary>
        public string Description { get; set; }

        /// <summary>
        /// tracing查询字段
        /// </summary>
        /// <returns></returns>
        public string GetSearchKey()
        {
            return OrderNo + "|" + OrderId;
        }
    }
}
