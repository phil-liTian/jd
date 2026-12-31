using Mc.PayCenter.Entity;
using Mc.PayCenter.Entity.Pay;
using Newtonsoft.Json;

namespace Mc.PayCenter.SDK.AliPay.AliRequest
{
    public class AliJsPayRequest:AliPayData<AliJsPayContent>
    {
        /// <summary>
        /// 支付宝服务器通知地址
        /// </summary>
        [HttpParam("notify_url")]
        [JsonProperty("notify_url")]
        public string NotifyUrl { get; set; }
        [HttpParam("return_url")]
        [JsonProperty("return_url")]
        public string ReturnUrl { get; set; }
        public AliJsPayRequest()
        {
            Method = "alipay.trade.create";
            NotifyUrl = AliPayConfig.NotifyUrl;
            ReturnUrl = "http://www.mallcoo.cn/";
        }

        public override void Init<TOrder>(TOrder order, AliPayAccount account)
        {
            var payOrder = order as PaymentOrder;
            if (payOrder == null)
                throw new AliPayException($"应传入{nameof(PaymentOrder)}的实例");
            base.Init(order, account);
            var time = (payOrder.ExpireTime - payOrder.CreateTime).Minutes;
            NotifyUrl = Util.GlobalConfigContainerUtil.Instance().AliJsNotifyUrl;

 
        
            //ReturnUrl = "http://www.mallcoo.cn/";
            BizContent = new AliJsPayContent
            {
                Body =$"{ payOrder.Body }accountversion={ account.Version }",
                OutTradeNo = payOrder.Id,
                //ProductCode = "QUICK_WAP_PAY",
                Subject = payOrder.OrderDes,
                TimeoutExpire = $"{time}m",
                TotalAmount = payOrder.Amount,
                SellerId = account.SellerId,
                BuyerId = "",        
                //StoreId = null,
            };
        }
    }

    public class AliJsPayContent
    {
        /// <summary>
        /// 交易描述
        /// </summary>
        [HttpParam("body")]
        [JsonProperty("body")]
        public string Body { get; set; }

        /// <summary>
        /// 商品标题
        /// </summary>
        [HttpParam("subject")]
        [JsonProperty("subject")]
        public string Subject { get; set; }
        /// <summary>
        /// 商家订单号
        /// </summary>
        [HttpParam("out_trade_no")]
        [JsonProperty("out_trade_no")]
        public string OutTradeNo { get; set; }
        /// <summary>
        /// 交易过期时间 60m 表示60分钟
        /// </summary>
        [HttpParam("timeout_express")]
        [JsonProperty("timeout_express")]
        public string TimeoutExpire { get; set; }
        /// <summary>
        /// 订单金额
        /// </summary>
        [HttpParam("total_amount")]
        [JsonProperty("total_amount")]
        public decimal TotalAmount { get; set; }
        /// <summary>
        /// 收款支付宝ID
        /// </summary>
        [HttpParam("seller_id")]
        [JsonProperty("seller_id")]
        public string SellerId { get; set; }
        /// <summary>
        /// 可打折金额
        /// </summary>
        [HttpParam("discountable_amount")]
        [JsonProperty("discountable_amount")]
        public decimal? DiscountableAmount { get; set; }
        /// <summary>
        /// 买家的支付宝唯一用户号
        /// </summary>
        [HttpParam("buyer_id")]
        [JsonProperty("buyer_id")]
        public string BuyerId { get; set; }
        /// <summary>
        /// 订单包含的商品列表信息
        /// </summary>
        [HttpParam("goods_detail")]
        [JsonProperty("goods_detail")]
        public GoodsDetail[] GoodsDetail { get; set; }
        /// <summary>
        ///商户操作员编号
        /// </summary>
        [HttpParam("operator_id")]
        [JsonProperty("operator_id")]
        public string OperatorId { get; set; }
        /// <summary>
        /// 商户门店编号
        /// </summary>
        [HttpParam("store_id")]
        [JsonProperty("store_id")]
        public string StoreId { get; set; }
        /// <summary>
        /// 商户机具终端编号
        /// </summary>
        [HttpParam("terminal_id")]
        [JsonProperty("terminal_id")]
        public string TerminalId { get; set; }
        /// <summary>
        /// 业务扩展参数
        /// </summary>
        [HttpParam("extend_params")]
        [JsonProperty("extend_params")]
        public ExtendParams ExtendParams { get; set; }

        /// <summary>
        /// 活动埋点参数
        /// </summary>
        [HttpParam("promo_params")]
        [JsonProperty("promo_params")]
        public PromoParams PromoParams { get; set; }
    }
    /// <summary>
    /// 订单商品详情列表
    /// </summary>
    public class GoodsDetail
    {
        /// <summary>
        /// 商品的编号
        /// </summary>
        [HttpParam("goods_id")]
        [JsonProperty("goods_id")]
        public string GoodsId { get; set; }
        /// <summary>
        /// 商品名称
        /// </summary>
        [HttpParam("goods_name")]
        [JsonProperty("goods_name")]
        public string GoodsName { get; set; }
        /// <summary>
        /// 商品类目	
        /// </summary>
        [HttpParam("goods_category")]
        [JsonProperty("goods_category")]
        public string GoodsCategory { get; set; }
        /// <summary>
        /// 商品单价，单位为元
        /// </summary>
        [HttpParam("price")]
        [JsonProperty("price")]
        public decimal Price { get; set; }
        /// <summary>
        /// 商品数量
        /// </summary>
        [HttpParam("quantity")]
        [JsonProperty("quantity")]
        public int Quantity { get; set; }
        /// <summary>
        /// 商品描述信息
        /// </summary>
        [HttpParam("body")]
        [JsonProperty("body")]
        public string Body { get; set; }
        /// <summary>
        /// 商品的展示地址
        /// </summary>
        [HttpParam("show_url")]
        [JsonProperty("show_url")]
        public string ShowUrl { get; set; }
    }

    public class ExtendParams
    {
        /// <summary>
        /// 系统商编号（作为系统商返佣数据提取的依据，请填写系统商签约协议的PID）
        /// </summary>
        [HttpParam("sys_service_provider_id")]
        [JsonProperty("sys_service_provider_id")]
        public string SysServiceProviderId { get; set; }

        [HttpParam("industry_reflux_info")]
        [JsonProperty("industry_reflux_info")]
        public string IndustryRefluxInfo { get; set; }
    }
    /// <summary>
    /// 营销参数
    /// </summary>
    public class PromoParams
    {
        /// <summary>
        /// 停车场编号
        /// </summary>
        [HttpParam("parking_id")]
        [JsonProperty("parking_id")]
        public string ParkingId { get; set; }
    }

    public class IndustryRefluxInfo
    {

        /// <summary>
        /// 场景标识 parking_fee_order
        /// </summary>
        [HttpParam("scene_code")]
        [JsonProperty("scene_code")]
        public string SceneCode { get; set; }

        /// <summary>
        /// 渠道   
        /// </summary>
        [HttpParam("channel")]
        [JsonProperty("channel")]
        public string Channel { get; set; }

        /// <summary>
        /// 场景数据
        /// </summary>
        [HttpParam("scene_data")]
        [JsonProperty("scene_data")]
        public SceneData SceneData { get; set; }

    }

    public class SceneData
    {
        /// <summary>
        /// 车牌号   
        /// </summary>
        [HttpParam("license_plate")]
        [JsonProperty("license_plate")]
        public string LicensePlate { get; set; }
        /// <summary>
        /// 入场时间   YY-MM-DD HH:MM:SS
        /// </summary>
        [HttpParam("start_time")]
        [JsonProperty("start_time")]
        public string StartTime { get; set; }
        ///// <summary>
        ///// 支付时间
        ///// </summary>
        //[HttpParam("end_time")]
        //[JsonProperty("end_time")]
        //public string EndTime { get; set; }
        ///// <summary>
        ///// 停车时长
        ///// </summary>
        //[HttpParam("parking_time")]
        //[JsonProperty("parking_time")]
        //public string ParkingTime { get; set; }
        /// <summary>
        /// 停车场ID
        /// </summary>
        [HttpParam("parking_lot_id")]
        [JsonProperty("parking_lot_id")]
        public string ParkingLotId { get; set; }
        ///// <summary>
        ///// 停车场名称
        ///// </summary>
        //[HttpParam("parkling_lot_name")]
        //[JsonProperty("parkling_lot_name")]
        //public string ParklingLotNname { get; set; }
        ///// <summary>
        ///// 停车场经度
        ///// </summary>
        //[HttpParam("parking_lot_longitude")]
        //[JsonProperty("parking_lot_longitude")]
        //public string ParkingLotLongitude { get; set; }
        ///// <summary>
        ///// 停车场纬度
        ///// </summary>
        //[HttpParam("parking_lot_latitude")]
        //[JsonProperty("parking_lot_latitude")]
        //public string ParkingLotLatitude { get; set; }
        ///// <summary>
        ///// 城市编码
        ///// </summary>
        //[HttpParam("city_code")]
        //[JsonProperty("city_code")]
        //public string CityCode { get; set; }

    }
}
