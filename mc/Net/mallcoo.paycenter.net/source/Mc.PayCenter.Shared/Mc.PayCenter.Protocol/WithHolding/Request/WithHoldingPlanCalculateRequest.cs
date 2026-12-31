using Mc.PayCenter.Enum;
using Raven.Rpc.IContractModel;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.PayCenter.Protocol
{
    /// <summary>
    /// 分期试算的请求参数
    /// </summary>
    public class WithHoldingPlanCalculateRequest : RequestModel, ISearchKey
    {
        /// <summary>
        /// 支付渠道
        /// </summary>
        public int PayChannel { get; set; }

        /// <summary>
        /// 支付中心订单号
        /// </summary>
        public string PayOrderId { get; set; }

        /// <summary>
        /// 商场MallId
        /// </summary>
        public long MallId { get; set; }

        /// <summary>
        /// searchKey
        /// </summary>
        /// <returns></returns>
        public string GetSearchKey()
        {
            return PayOrderId ?? "";
        }
    }


}
