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
    /// 支付宝免密V2版本订单查询请求参数
    /// </summary>
    public class AliNoSecV2QueryRequest : AliNoSecV2PayData<AliNoSecV2QueryContent>
    {
        public AliNoSecV2QueryRequest()
        {
            Method = "alipay.eco.mycar.parking.pay.query";
        }
        /// <summary>
        /// 加载参数
        /// </summary>
        /// <typeparam name="TOrder"></typeparam>
        /// <param name="order"></param>
        /// <param name="account"></param>
        public override void Init<TOrder>(TOrder order, AliPayAccount account)
        {
            var payOrder = order as PaymentOrder;
            if (payOrder == null)
                throw new AliPayException($"应传入{nameof(PaymentOrder)}的实例");
            base.Init(order, account);
            BizContent = new AliNoSecV2QueryContent
            {
                OutOrderNo = payOrder.Id,
                PlateColor = "",
                PlateNo = ""
            };
            SignType = "RSA2";
        }
    }
    /// <summary>
    /// V2版本订单查询文本
    /// </summary>
    public class AliNoSecV2QueryContent
    {
        /// <summary>
        /// 外部订单号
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
    }

}
