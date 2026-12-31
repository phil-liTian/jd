using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.PayCenter.SDK.WxPointNoSecPay
{
    /// <summary>
    /// 微信支付分免密支付下单返回参数
    /// </summary>
    public class WxPointNoSecPayResult:WxPointNoSecPayResultBase
    {  
        /// <summary>
       /// 公众号appid
       /// </summary>
        [HttpParam("appid")]
        public string appid { get; set; }

        /// <summary>
        /// 子商户应用ID
        /// </summary>
        [HttpParam("sub_appid")]
        public string sub_appid { get; set; }
        /// <summary>
        /// 商户号
        /// </summary>
        [HttpParam("sp_mchid")]
        public string sp_mchid { get; set; }
        /// <summary>
        /// 子商户号
        /// </summary>
        [HttpParam("sub_mchid")]
        public string sub_mchid { get; set; }
        /// <summary>
        /// 服务描述
        /// </summary>
        [HttpParam("description")]
        public string description { get; set; }
        /// <summary>
        /// 订单创建时间
        /// </summary>
        [HttpParam("create_time")]
        public string create_time { get; set; }

        /// <summary>
        /// 商户订单号
        /// </summary>
        [HttpParam("out_trade_no")]
        public string out_trade_no { get; set; }

        /// <summary>
        /// 交易状态,SUCCESS：支付成功,ACCEPTED：已接收，等待扣款,PAY_FAIL：支付失败(其他原因，如银行返回失败)，REFUND：转入退款
        /// </summary>
        [HttpParam("trade_state")]
        public string trade_state { get; set; }

        /// <summary>
        /// 交易状态描述
        /// </summary>
        [HttpParam("trade_state_description")]
        public string trade_state_description { get; set; }

        /// <summary>
        /// 支付完成时间
        /// </summary>
        [HttpParam("success_time")]
        public string success_time { get; set; }

        /// <summary>
        /// 付款银行
        /// </summary>
        [HttpParam("bank_type")]
        public string bank_type { get; set; }

        /// <summary>
        /// 用户是否已还款
        /// </summary>
        [HttpParam("user_repaid")]
        public string user_repaid { get; set; }

        /// <summary>
        /// 附加数据
        /// </summary>
        [HttpParam("attach")]
        public string attach { get; set; }

        /// <summary>
        /// 交易场景值，目前支持PARKING：车场停车场景
        /// </summary>
        [HttpParam("trade_scene")]
        public string trade_scene { get; set; }
        /// <summary>
        /// 停车场景信息
        /// </summary>
        public WxPointParkingModel parking_info { get; set; }

        /// <summary>
        /// 支付者信息
        /// </summary>
        public WxPointPayerInfo payer { get; set; }

        /// <summary>
        /// 订单金额信息
        /// </summary>
        public WxPointAmountInfo amount { get; set; }

        /// <summary>
        /// 优惠信息
        /// </summary>
        public List<WxPointPromotion> promotion_detail { get; set; }
    }
    /// <summary>
    /// 优惠信息
    /// </summary>
    public class WxPointPromotion
    {
        /// <summary>
        /// 券或者立减优惠id
        /// </summary>
        [HttpParam("coupon_id")]
        public string coupon_id { get; set; }
        /// <summary>
        /// 优惠名称
        /// </summary>
        [HttpParam("name")]
        public string name { get; set; }
        /// <summary>
        /// 优惠范围
        /// </summary>
        [HttpParam("scope")]
        public string scope { get; set; }
        /// <summary>
        /// 优惠类型
        /// </summary>
        [HttpParam("type")]
        public string type { get; set; }
        /// <summary>
        /// 在微信商户后台配置的批次ID
        /// </summary>
        [HttpParam("stock_id")]
        public string stock_id { get; set; }
        /// <summary>
        /// 优惠券面额
        /// </summary>
        [HttpParam("amount")]
        public string amount { get; set; }
        /// <summary>
        /// 微信出资
        /// </summary>
        [HttpParam("wechatpay_contribute")]
        public string wechatpay_contribute { get; set; }
        /// <summary>
        /// 商户出资
        /// </summary>
        [HttpParam("merchant_contribute")]
        public string merchant_contribute { get; set; }
        /// <summary>
        /// 其他出资
        /// </summary>
        [HttpParam("other_contribute")]
        public string other_contribute { get; set; }
        /// <summary>
        /// 优惠币种
        /// </summary>
        [HttpParam("currency")]
        public string currency { get; set; }
    }
    /// <summary>
    /// 订单金额信息
    /// </summary>
    public class WxPointAmountInfo
    {
        /// <summary>
        /// 订单金额
        /// </summary>
        [HttpParam("total")]
        public long total { get; set; }
        /// <summary>
        /// 货币类型
        /// </summary>
        [HttpParam("currency")]
        public string currency { get; set; }
        /// <summary>
        /// 用户实际支付金额
        /// </summary>
        [HttpParam("payer_total")]
        public string payer_total { get; set; }
        /// <summary>
        /// 折扣
        /// </summary>
        [HttpParam("discount_total")]
        public string discount_total { get; set; }
       
    }

    /// <summary>
    /// 支付者信息
    /// </summary>
    public class WxPointPayerInfo
    {
        /// <summary>
        /// 用户在appid下的标识
        /// </summary>
        [HttpParam("openid")]
        public string openid { get; set; }
        /// <summary>
        /// 用户在sub_appid下的标识
        /// </summary>
        [HttpParam("sub_openid")]
        public string sub_openid { get; set; }

    }
}
