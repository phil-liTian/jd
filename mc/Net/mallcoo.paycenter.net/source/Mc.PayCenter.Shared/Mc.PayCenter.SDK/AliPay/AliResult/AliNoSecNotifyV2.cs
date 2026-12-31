using Mc.PayCenter.Entity.Pay;
using Mc.PayCenter.Enum;
using Mc.PayCenter.SDK.McNotify;
using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.PayCenter.SDK.AliPay.AliResult
{



    /// <summary>
    /// 支付宝免密支付通知报文V2版本
    /// </summary>
    public class AliNotifyContent : AliData
    {

        /// <summary>
        /// 类型
        /// </summary>
        [JsonProperty("charset")]
        public string CharSet { get; set; }
        /// <summary>
        ///时间戳
        /// </summary>
        [JsonProperty("utc_timestamp")]
        public string UtcTimeStamp { get; set; }
        /// <summary>
        /// 签名
        /// </summary>
        [HttpParam("sign", false)]
        [JsonProperty("sign")]
        public string Sign { get; set; }
        /// <summary>
        /// 支付宝分配给开发者的应用ID
        /// </summary>
        [HttpParam("app_id")]
        public string AppId { get; set; }

        /// <summary>
        /// 版本号 固定为1.0
        /// </summary>
        [HttpParam("version")]
        [JsonProperty("version")]
        public string Version { get; set; }

        /// <summary>
        /// 签名类型RSA
        /// </summary>
        [HttpParam("sign_type")]
        [JsonProperty("sign_type")]
        public string SignType { get; set; }

        /// <summary>
        /// 通知Id
        /// </summary>
        [HttpParam("notify_id")]
        public string NotifyId { get; set; }

        /// <summary>
        /// 方法名
        /// </summary>
        [HttpParam("msg_method")]
        public string MsgMethod { get; set; }

        /// <summary>
        /// 业务通知文本
        /// </summary>
        [HttpParam("biz_content")]
        public string BizContent { get; set; }


        public override void Init<TOrder>(TOrder order, AliPayAccount account)
        {
            throw new NotImplementedException();
        }

        public override void SetSign(string sign)
        {
            throw new NotImplementedException();
        }


    }




    /// <summary>
    /// 业务通知文本
    /// </summary>
    public class AliNoSecNotifyV2 : IPayNotify
    {
        /// <summary>
        /// 类型
        /// </summary>
        [JsonProperty("biz_type")]
        public string BizType { get; set; }

        /// <summary>
        /// 业务处理成功时间
        /// </summary>
        [JsonProperty("biz_time")]
        public string BizTime { get; set; }

        /// <summary>
        /// 支付宝停车平台订单号
        /// </summary>
        [JsonProperty("parking_order_no")]
        public string ParkingOrderNo { get; set; }

        /// <summary>
        /// 外部商户订单号
        /// </summary>
        [JsonProperty("out_order_no")]
        public string OutOrderNo { get; set; }
        /// <summary>
        /// 车牌号
        /// </summary>
        [JsonProperty("plate_no")]
        public string PlateNo { get; set; }

        /// <summary>
        /// 车牌颜色
        /// </summary>
        [JsonProperty("plate_color")]
        public string PlateColor { get; set; }
        /// <summary>
        /// 订单金额
        /// </summary>
        [JsonProperty("total_amount")]
        public string TotalAmount { get; set; }
        /// <summary>
        /// 支付宝的唯一交易流水号
        /// </summary>
        [JsonProperty("trade_no")]
        public string TradeNo { get; set; }

        /// <summary>
        /// 成功 失败 处理中 已退款 已撤销
        /// </summary>
        [JsonProperty("order_status")]
        public string OrderStatus { get; set; }
        /// <summary>
        ///扣款时间
        /// </summary>
        [JsonProperty("gmt_pay")]
        public string GmtPay { get; set; }

        /// <summary>
        ///交易失败原因描述
        /// </summary>
        [JsonProperty("trade_desc")]
        public string trade_desc { get; set; }

        /// <summary>
        ///业务扩展参数
        /// </summary>
        [JsonProperty("biz_ext_info")]
        public string BizExtInfo { get; set; }

        public int GetAccountVersion()
        {
            return 0;
        }

        public decimal GetAmount()
        {
            return Convert.ToDecimal(TotalAmount);
        }

        public string GetOutTradeNo()
        {
            return OutOrderNo;
        }
        public PaymentNotify ToPaymentNotify(int channel)
        {
            return new PaymentNotify
            {
                SellerId = "",
                Buyer = "",
                Channel = channel,
                OutTradeNo = OutOrderNo,
                TimeEnd = DateTime.Parse(GmtPay),
                TradeState = OrderStatus,
                TransactionId = TradeNo,
            };
        }
    }
}
