using Mc.PayCenter.Entity;
using Mc.PayCenter.Entity.Pay;
using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.PayCenter.SDK.AliPay.AliRequest
{
    /// <summary>
    /// 支付宝免密支付V2版本撤销请求参数
    /// </summary>
    public class AliNoSecV2CancelRequest : AliNoSecV2PayData<NoSecV2CancelContent>
    {
        public AliNoSecV2CancelRequest()
        {
            Method = "alipay.eco.mycar.parking.pay.cancel";
        }

        public override void Init<TOrder>(TOrder order, AliPayAccount account)
        {
            var payOrder = order as RefundOrder;
            if (payOrder == null)
                throw new AliPayException($"应传入{nameof(RefundOrder)}的实例");
            base.Init(order, account);
            BizContent = new NoSecV2CancelContent
            {
                OutOrderNo = payOrder.PayOrderId,
                Subject = payOrder.RefundDes,
                SellerId = account.AppId,
                TotalAmount = payOrder.RefundAmount.ToString(),
                PayScene = "PLATE_PAY",
                ParkingId = "",
                SerialNo = "",
                PlateColor = "",
                PlateNo = ""
            };
            SignType = "RSA2";
        }
    }

    /// <summary>
    /// V2版本
    /// </summary>
    public class NoSecV2CancelContent
    {
        /// <summary>
        /// 外部订单号
        /// </summary>
        [JsonProperty("out_order_no")]
        public string OutOrderNo { get; set; }

        /// <summary>
        /// 进场流水号
        /// </summary>
        [JsonProperty("serial_no")]
        public string SerialNo { get; set; }

        /// <summary>
        /// 订单标题
        /// </summary>
        [JsonProperty("subject")]
        public string Subject { get; set; }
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
        /// 支付宝车场ID
        /// </summary>
        [JsonProperty("parking_id")]
        public string ParkingId { get; set; }
        /// <summary>
        /// 外部车场ID
        /// </summary>
        [JsonProperty("out_parking_id")]
        public string OutParkingId { get; set; }
        /// <summary>
        /// 收款人支付宝账号
        /// </summary>
        [JsonProperty("seller_id")]
        public string SellerId { get; set; }

        /// <summary>
        /// 进场时间(格式"YYYY-MM-DD HH:mm:ss"，24小时制)
        /// </summary>
        [JsonProperty("in_time")]
        public string InTime { get; set; }
        /// <summary>
        /// 出场时间(格式"YYYY-MM-DD HH:mm:ss"，24小时制)
        /// </summary>
        [JsonProperty("out_time")]
        public string OutTime { get; set; }
        /// <summary>
        /// 支付场景 PLATE_PAY：OCR识别车牌代扣。ETC_PAY：ETC识别车牌代扣。
        /// </summary>
        [JsonProperty("pay_scene")]
        public string PayScene { get; set; }

        /// <summary>
        /// 营销对象
        /// </summary>
        [HttpParam("promo")]
        [JsonProperty("promo")]
        public string Promo { get; set; }
    }
}
