using Mc.PayCenter.Entity;
using Mc.PayCenter.Entity.Pay;
using Mc.PayCenter.Util;

namespace Mc.PayCenter.SDK.WxPointNoSecPay
{
    /// <summary>
    /// 微信支付分扣费受理请求参数
    /// </summary>
    public class WxPointNoSecPayRequest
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
        /// 附加数据
        /// </summary>
        [HttpParam("attach")]
        public string attach { get; set; }
        /// <summary>
        /// 商户订单号
        /// </summary>
        [HttpParam("out_trade_no")]
        public string out_trade_no { get; set; }

        /// <summary>
        /// 交易场景值，目前支持PARKING：车场停车场景
        /// </summary>
        [HttpParam("trade_scene")]
        public string trade_scene => "PARKING";

        /// <summary>
        /// 订单优惠标记
        /// </summary>
        [HttpParam("goods_tag")]
        public string goods_tag { get; set; }
        /// <summary>
        /// 回调通知url，注意回调url只接受https
        /// </summary>
        [HttpParam("notify_url")]
        public string notify_url { get; set; }

        /// <summary>
        /// 订单金额信息
        /// </summary>
        [HttpParam("amount")]
        public WxPointAmount amount { get; set; }

        /// <summary>
        /// 停车场景信息
        /// </summary>
        [HttpParam("parking_info")]
        public WxPointParkingModel parking_info { get; set; }


        public WxPointNoSecPayRequest(PaymentOrder order, WxPayAccount account, ParkingExtend parkingExtend)
        {
            sub_appid = account.AppId;
            sub_mchid = account.MchId;
            description = order.OrderDes;
            out_trade_no = order.Id;
            attach= $"{order.Body}_accountversion={order.PayAccountVersion}";
            notify_url = GlobalConfigContainerUtil.Instance().WxPointNoSecNotifyUrl + order.Id;

            amount = new WxPointAmount() {

                currency = "CNY",
                total = Convert.ToInt32(order.Amount * 100)
            };
            parking_info = new WxPointParkingModel()
            {
                parking_id=parkingExtend.ParkingEntryId,
                plate_number=parkingExtend.CarNumber,
                plate_color=parkingExtend.PlateColor,
                start_time=parkingExtend.StartTime.ToString("yyyy-MM-ddTHH:mm:sszzz"),
                end_time=parkingExtend.EndTime.ToString("yyyy-MM-ddTHH:mm:sszzz"),
                parking_name=parkingExtend.ParkingName,
                charging_duration=parkingExtend.ChargingTime,
                device_id=parkingExtend.DeviceId
            };
            appid = account.ParentAppId;
        }
    }

    /// <summary>
    /// 订单金额信息
    /// </summary>
    public class WxPointAmount
    {
        /// <summary>
        /// 订单金额
        /// </summary>
        [HttpParam("total")]
        public int total { get; set; }

        /// <summary>
        /// 货币类型
        /// </summary>
        [HttpParam("currency")]
        public string currency { get; set; }
    }
}
