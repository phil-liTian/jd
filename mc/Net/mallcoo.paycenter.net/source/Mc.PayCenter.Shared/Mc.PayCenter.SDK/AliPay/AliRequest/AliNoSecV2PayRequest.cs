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
    /// V2版本支付宝免密支付请求参数
    /// </summary>
    public class AliNoSecV2PayRequest : AliNoSecV2PayData<NoSecV2Content>
    {
        public AliNoSecV2PayRequest()
        {
            Method = "alipay.eco.mycar.parking.pay.apply";
        }

        public override void Init<TOrder>(TOrder order, AliPayAccount account)
        {
            var payOrder = order as PaymentOrder;
            if (payOrder == null)
                throw new AliPayException($"应传入{nameof(PaymentOrder)}的实例");
            base.Init(order, account);
            BizContent = new NoSecV2Content
            {
                OutOrderNo = payOrder.Id,
                Subject = payOrder.OrderDes,
                SellerId = account.AppId,
                TotalAmount=payOrder.Amount.ToString(),
                PayScene= "PLATE_PAY",
                ParkingId = "",
                SerialNo="",
                PlateColor="",
                PlateNo="",
                Promo = new PromoParamsV2 { AgentPId = AliPayConfig.ServicePidV2 }
            };
            SignType = "RSA2";
            
        }
    }

    /// <summary>
    /// V2版本
    /// </summary>
    public class NoSecV2Content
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
        [JsonProperty("promo")]
        public PromoParamsV2 Promo { get; set; }
    }

    /// <summary>
    /// 营销对象
    /// </summary>
    public class PromoParamsV2
    {
        /// <summary>
        /// 停车交易返佣pid
        /// </summary>
        [JsonProperty("agent_pid")]
        public string AgentPId { get; set; }
    }
}
