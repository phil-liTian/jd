using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.PayCenter.SDK.WxPayNew.WxRequest
{
    /// <summary>
    /// 分账
    /// </summary>
    public class OrderSharingRequest
    {

        /// <summary>
        /// 电商平台的appid
        /// </summary>
        public string appid { get; set; }
        /// <summary>
        /// 分帐方二级商户号
        /// </summary>
        public string sub_mchid { get; set; }

        /// <summary>
        /// 微信订单号
        /// </summary>
        public string transaction_id { get; set; }
        /// <summary>
        /// 商户分账单号,同一分账单号多次请求等同一次
        /// </summary>
        public string out_order_no { get; set; }
        /// <summary>
        /// 分账接收方列表，支持设置出资商户作为分账接收方，单次分账最多可有5个分账接收方
        /// </summary>
        public List<receiver> receivers { get; set; }
        /// <summary>
        /// 是否分账完成
        /// </summary>
        public bool finish { get; set; }
    }

    public class receiver
    {
        /// <summary>
        /// 分账接收方类型
        /// </summary>
        public string type { get; set; }

        /// <summary>
        /// 分账接收方账号
        /// </summary>
        public string receiver_account { get; set; }
        /// <summary>
        /// 分账金额
        /// </summary>
        public long amount { get; set; }
        /// <summary>
        /// 分账描述
        /// </summary>
        public string description { get; set; }
        /// <summary>
        /// 分账个人姓名
        /// </summary>
        public string receiver_name { get; set; }
    }
}
