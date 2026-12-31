using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.PayCenter.OffLineContract
{
    /// <summary>
    /// 通知参数
    /// </summary>
    public class WxTradeNoticeParameters
    {
        /// <summary>
        /// 商圈商户号
        /// </summary>
        public string MchId { get; set; }

        /// <summary>
        /// 商圈商户名称
        /// </summary>
        public string MerchantName { get; set; }

        /// <summary>
        /// 门店名称
        /// </summary>
        public string ShopName { get; set; }

        /// <summary>
        /// 门店编号
        /// </summary>
        public string ShopNumber { get; set; }
        /// <summary>
        /// 用户openid
        /// </summary>
        public string OpenId { get; set; }
        /// <summary>
        /// 会员卡code
        /// </summary>
        public string Code { get; set; }

        /// <summary>
        /// 小程序appid，顾客授权时使用的小程序的appid
        /// </summary>
        public string AppId { get; set; }
        /// <summary>
        /// 用户实际消费金额（分）
        /// </summary>
        public string PayAmount { get; set; }
        /// <summary>
        /// 交易完成时间
        /// </summary>
        public string PayTime { get; set; }
        /// <summary>
        /// 退款完成时间
        /// </summary>
        public string RefundTime { get; set; }
        /// <summary>
        /// 用户退款金额（分）
        /// </summary>
        public string RefundAmount { get; set; }
        /// <summary>
        /// 微信支付订单号
        /// </summary>
        public string TransactionId { get; set; }
        /// <summary>
        /// 微信支付订单号
        /// </summary>
        public string RefundId { get; set; }
        /// <summary>
        /// 1:正向交易，2：退货
        /// </summary>
        public int TradeType { get; set; }

        /// <summary>
        /// 线下积分提交类型, 0：无意义， 1:自动提交，2：手动提交
        /// </summary>
        public int  CommitType { get; set; }
        /// <summary>
        /// 手动提交积分标记
        /// </summary>
        public string CommitTag { get; set; }
    }
}
