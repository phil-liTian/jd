using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShoppingMall.ThirdParty.Service.Impl.JDJingXuan.Response
{
    /// <summary>
    /// 退单
    /// </summary>
    public class JDJXRefundOrderModel
    {
        /// <summary>
        /// 结果
        /// 1-成功  2-权益已超过可退订时效 3-系统异常 4-该订单不符合退订规则
        /// </summary>
        public int resultStatus { get; set; }

        /// <summary>
        /// 结果信息
        /// 成功
        /// 权益已超过可退订时效
        /// 系统异常
        /// 该订单不符合退订规则
        /// </summary>
        public string resultMessage { get; set; }
    }
}
