using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.PayCenter.SDK.WxPointNoSecPay
{
    /// <summary>
    /// 微信支付分支付通知参数
    /// </summary>
    public class WxPointCallbackResult
    {
        /// <summary>
        /// 通知ID
        /// </summary>
        public string id { get; set; }
        /// <summary>
        /// 通知创建时间
        /// </summary>
        public string create_time { get; set; }
        /// <summary>
        /// 通知类型
        /// </summary>
        public string event_type { get; set; }
        /// <summary>
        /// 通知数据类型
        /// </summary>
        public string resource_type { get; set; }
        /// <summary>
        /// 通知数据
        /// </summary>
        public WxPointResource resource { get; set; }
        /// <summary>
        /// 回调摘要
        /// </summary>
        public string summary { get; set; }
    }
    /// <summary>
    /// -通知数据信息
    /// </summary>
    public class WxPointResource
    {
        /// <summary>
        /// 加密算法类型
        /// </summary>
        public string algorithm { get; set; }
        /// <summary>
        /// 数据密文
        /// </summary>
        public string ciphertext { get; set; }
        /// <summary>
        /// 附加数据
        /// </summary>
        public string associated_data { get; set; }
        /// <summary>
        /// 随机串
        /// </summary>
        public string nonce { get; set; }
    }
}
