using Raven.Rpc.IContractModel;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.PayCenter.Protocol
{
    /// <summary>
    /// 云闪付商圈通知请求
    /// </summary>
    public class YunShanFuTradeRequest : RequestModel, ISearchKey
    {
        /// <summary>
        /// 支付通知字符串
        /// </summary>
        public string NotifyStr { get; set; }
        /// <summary>
        /// 交易单号
        /// </summary>
        public string TradeNo { get; set; }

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
            return TradeNo;
        }
    }
}
