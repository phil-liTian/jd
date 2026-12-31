using Raven.Rpc.IContractModel;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.PayCenter.OffLineContract.Request
{
    /// <summary>
    /// 微信商圈通知请求
    /// </summary>
    public class WxOffLineOrderRequest : RequestModel
    {

        /// <summary>
        /// 支付通知字符串
        /// </summary>
        public string NotifyStr { get; set; }
        /// <summary>
        /// 加签字符串
        /// </summary>
        public string SignStr { get; set; }

        /// <summary>
        /// 随机字符串
        /// </summary>
        public string NonceStr { get; set; }
        /// <summary>
        /// 时间戳
        /// </summary>
        public string TimestampStr { get; set; }
    }
}
