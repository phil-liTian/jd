using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShoppingMall.ThirdParty.Service.Impl.JDMiniPay.Request
{
    /// <summary>
    /// 交易相关信息
    /// </summary>
    public class JDMiniPayReqInfo
    {
        /// <summary>
        /// 订单号
        /// </summary>
        public string orderId { get; set; }

        /// <summary>
        /// 订单类型
        /// </summary>
        public string orderType { get; set; }

        /// <summary>
        /// 金额-必须精确到小数点后2位
        /// </summary>
        public string total { get; set; }

        /// <summary>
        /// 业务类型-在参照业务方接入时已经分配，具体咨询各业务方产品
        /// </summary>
        public string toType { get;set; }

        /// <summary>
        /// 京东pin-底层系统需要，无真是pin时，可以是虚拟pin
        /// </summary>
        public string pin { get; set; }

        /// <summary>
        /// 商品名称（非必填）
        /// </summary>
        public string productName { get; set; }

        /// <summary>
        /// 金融业务Id-金融业务必填 金融台账业务ID
        /// </summary>

        public string skuMerchant { get; set; }

        /// <summary>
        /// 过期时间-yyyyMMddHHmmss，超时不再调用微信支付下单接口，当业务侧无法确地时间时，可采用订单取消时间
        /// </summary>
        public string expiredTime { get; set; }

        /// <summary>
        /// 小程序用户唯一ID
        /// </summary>
        public string openId { get; set; }

        /// <summary>
        /// 微信应用开发者ID
        /// </summary>
        public string wxAppId { get; set;}

        /// <summary>
        /// 微信应用开发者秘钥-仅在业务方无法获取openid时必传，用于支付侧获取openid
        /// </summary>
        public string wxAppSecret { get; set;}
    }
}
