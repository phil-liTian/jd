using Mc.Mall.Enum;
using Raven.Rpc.IContractModel;

namespace Mc.PayCenter.Protocol
{
    /// <summary>
    /// 订单日志查询参数
    /// </summary>
    public class OrderLogRequest:RequestModel,ISearchKey
    {
        /// <summary>
        /// 支付单或退款单ID
        /// </summary>
        public string OrderId { get; set; }
        /// <summary>
        /// 数据来源
        /// </summary>
        public int DataSource { get; set; }

        /// <summary>
        /// 用户ID
        /// </summary>
        public long UserId { get; set; }
        /// <summary>
        /// APP是否支持支付宝新版移动支付
        /// </summary>
        public bool SupportAliOpenPay { get; set; }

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
