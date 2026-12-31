using Mc.PayCenter.Enum;
using Mc.PayCenter.SDK.McNotify;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.PayCenter.SDK.WxPointNoSecPay
{
    /// <summary>
    /// 订单查询结果集
    /// </summary>
    public class WxPointNoSecQueryResult: WxPointNoSecPayResultBase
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
        /// 微信支付订单号
        /// </summary>
        [HttpParam("transaction_id")]
        public string transaction_id { get; set; }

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

        /// <summary>
        /// 获取支付通知
        /// </summary>
        /// <returns></returns>
        public PaymentNotify ToNotify()
        {
            var notify = new PaymentNotify
            {
                SellerId = sub_mchid,
                Buyer = payer.sub_openid,
                OutTradeNo = out_trade_no,
                TimeEnd = DateTime.Parse(success_time),
                TransactionId = transaction_id,
                TradeState = trade_state,
                Channel = (int)PayChannel.WxPointNoSec,
                AccountVersion =0
            };
            return notify;
        }
    }
}
