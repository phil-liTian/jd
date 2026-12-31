using Mc.PayCenter.Entity;
using Mc.PayCenter.Entity.Pay;
using Newtonsoft.Json;

namespace Mc.PayCenter.SDK.UmsPay.Contract
{
    /// <summary>
    /// 银联商务下单请求参数
    /// </summary>
    public class UmsMinPayRequest : UmsRequestBase
    {
        /// <summary>
        /// 商户订单号min = 6max = 32
        /// </summary>
        [HttpParam("merOrderId")]
        [JsonProperty("merOrderId")]
        public string MerOrderId { get; set; }
        /// <summary>
        /// 业务类型微信H5支付：H5DEFAULT 其他：YUEDANDEFAULT
        /// </summary>
        [HttpParam("instMid")]
        [JsonProperty("instMid")]
        public string InstMid { get; set; }
        /// <summary>
        /// 商品信息列表
        /// </summary>
        [HttpParam("goods")]
        [JsonProperty("goods")]
        public List<UmsMinPayGood> Goods { get; set; }
        /// <summary>
        /// 商户附加数据max = 255
        /// </summary>
        [HttpParam("attachedData")]
        [JsonProperty("attachedData")]
        public string AttachedData { get; set; }
        /// <summary>
        /// 订单过期时间
        /// </summary>
        [HttpParam("expireTime")]
        [JsonProperty("expireTime")]
        public string ExpireTime { get; set; }

        /// <summary>
        /// 商品标记，用于优惠活动
        /// </summary>
        [HttpParam("goodsTag")]
        [JsonProperty("goodsTag")]
        public string GoodsTag { get; set; }
        /// <summary>
        /// 商品交易单号
        /// </summary>
        [HttpParam("goodsTradeNo")]
        [JsonProperty("goodsTradeNo")]
        public string GoodsTradeNo { get; set; }
        /// <summary>
        /// 订单描述max = 255
        /// </summary>
        [HttpParam("orderDesc")]
        [JsonProperty("orderDesc")]
        public string OrderDes { get; set; }
        /// <summary>
        /// 订单原始金额，单位分，用于记录前端系统打折前的金额 
        /// </summary>
        [HttpParam("originalAmount")]
        [JsonProperty("originalAmount")]
        public int OriginalAmount { get; set; }
        /// <summary>
        /// 商品ID
        /// </summary>
        [HttpParam("productId")]
        [JsonProperty("productId")]
        public string ProductId { get; set; }
        /// <summary>
        /// 支付总金额，单位分
        /// </summary>
        [HttpParam("totalAmount")]
        [JsonProperty("totalAmount")]
        public int TotalAmount { get; set; }

        ///// <summary>
        /////分账标记
        ///// </summary>
        //[HttpParam("divisionFlag")]
        //[JsonProperty("divisionFlag")]
        //public bool DivisionFlag { get; set; }
        ///// <summary>
        ///// 平台商户分账金额
        ///// </summary>
        //[HttpParam("platformAmount")]
        //[JsonProperty("platformAmount")]
        //public int PlatformAmount { get; set; }
        /// <summary>
        /// 子商户分账订单
        /// </summary>
        [HttpParam("subOrders")]
        [JsonProperty("subOrders")]

        public List<UmsMinSubOrder> SubOrders { get; set; }

        /// <summary>
        /// 支付结果通知地址
        /// </summary>
        [HttpParam("notifyUrl")]
        [JsonProperty("notifyUrl")]
        public string NotifyUrl { get; set; }
        /// <summary>
        /// 网页跳转地址
        /// </summary>
        [HttpParam("returnUrl")]
        [JsonProperty("returnUrl")]
        public string ReturnUrl { get; set; }
        /// <summary>
        /// 网页跳转地址
        /// </summary>
        [HttpParam("showUrl")]
        [JsonProperty("showUrl")]
        public string ShowUrl { get; set; }

        /// <summary>
        ///标识是否是担保交易
        /// </summary>
        [HttpParam("secureTransaction")]
        [JsonProperty("secureTransaction")]
        public string SecureTransaction { get; set; }
        /// <summary>
        /// 微信子商户appId(max =32)
        /// </summary>
        [HttpParam("subAppId")]
        [JsonProperty("subAppId")]
        public string SubAppId { get; set; }
        /// <summary>
        /// 用户子标识（微信必传，自行调用微信平台接口获取）
        /// </summary>
        [HttpParam("subOpenId")]
        [JsonProperty("subOpenId")]
        public string SubOpenId { get; set; }
        /// <summary>
        /// 支付宝买家ID（支付宝必传，自行调用支付宝接口获取）
        /// </summary>
        [HttpParam("userId")]
        [JsonProperty("userId")]
        public string UserId { get; set; }
        /// <summary>
        /// 交易类型(必传)
        /// </summary>
        [HttpParam("tradeType")]
        [JsonProperty("tradeType")]
        public string TradeType { get; set; }
        /// <summary>
        /// 商户用户号(全民付必传)
        /// </summary>
        [HttpParam("merchantUserId")]
        [JsonProperty("merchantUserId")]
        public string MerchantUserId { get; set; }
        /// <summary>
        /// 手机号(全民付必传)
        /// </summary>
        [HttpParam("mobile")]
        [JsonProperty("mobile")]
        public string Mobile { get; set; }

        /// <summary>
        /// 是否需要限制信用卡支付
        /// </summary>
        [HttpParam("limitCreditCard")]
        [JsonProperty("limitCreditCard")]
        public string LimitCreditCard { get; set; }
        

       
        public UmsMinPayRequest(PaymentOrder order, UmsWxPayAccount account) : base(account)
        {
            MsgId = order.Id;
            //银联商户订单号最长长度为32
            MerOrderId = account.MsgSrcId + order.Id;
            MsgType = "wx.unifiedOrder";
            InstMid = account.InstMid;
            Mid =account.MerId;
            AttachedData = account.Version.ToString();
            OrderDes = order.OrderDes;
            OriginalAmount = (int)(order.Amount * 100);
            TotalAmount = (int)(order.Amount * 100);
            NotifyUrl = Util.GlobalConfigContainerUtil.Instance().UmsMinNotifyUrl;
            ReturnUrl = order.ReturnUrl;
            ExpireTime = order.ExpireTime.ToString("yyyy-MM-dd HH:mm:ss");
            TradeType = "MINI";
            //银联商务，传入该参数后，异步通知时验签可能会报错。先不传
            SrcReserve = order.OrderDes;
            SubAppId = account.AppID;
            //Goods = new List<UmsMinPayGood>
            //{
            //    new UmsMinPayGood
            //    {
            //        Body = order.OrderDes,
            //        GoodsName = order.Body,
            //        Price = (long)(order.Amount*100),
            //        Discount=1,
            //        Unit="1",
            //        GoodsId="1",
            //        Quantity=1,
            //        GoodsCategory="1",
            //        SubMerchantId="1",
            //        SubOrderAmount=1
            //    }
            //};
        }
    }

    public class UmsMinSubOrder
    {
        /// <summary>
        /// 子商户号
        /// </summary>
        [HttpParam("mid")]
        [JsonProperty("mid")]
        public string Mid { get; set; }
        /// <summary>
        /// 子商户分账金额
        /// </summary>
        [HttpParam("totalAmount")]
        [JsonProperty("totalAmount")]
        public int TotalAmount { get; set; }
    }

    public class UmsMinPayGood
    {
        ///// <summary>
        ///// 
        ///// </summary>
        //[HttpParam("discount")]
        //[JsonProperty("Discount")]
        //public long Discount { get; set; }
        ///// <summary>
        ///// 商品名称
        ///// </summary>
        //[HttpParam("unit")]
        //[JsonProperty("Unit")]
        //public string Unit { get; set; }
        ///// <summary>
        /////商品ID
        ///// </summary>
        //[HttpParam("goodsId")]
        //[JsonProperty("goodsId")]
        //public string GoodsId { get; set; }
        ///// <summary>
        ///// 商品名称
        ///// </summary>
        //[HttpParam("goodsName")]
        //[JsonProperty("goodsName")]
        //public string GoodsName { get; set; }
        ///// <summary>
        ///// 商品数量
        ///// </summary>
        //[HttpParam("quantity")]
        //[JsonProperty("quantity")]
        //public long Quantity { get; set; }
        ///// <summary>
        ///// 商品单价（分）
        ///// </summary>
        //[HttpParam("price")]
        //[JsonProperty("price")]
        //public long Price { get; set; }
        ///// <summary>
        ///// 商品分类
        ///// </summary>
        //[HttpParam("goodsCategory")]
        //[JsonProperty("goodsCategory")]
        //public string GoodsCategory { get; set; }
        ///// <summary>
        ///// 商品说明
        ///// </summary>
        //[HttpParam("body")]
        //[JsonProperty("body")]
        //public string Body { get; set; }
        ///// <summary>
        ///// 子商户号
        ///// </summary>
        //[HttpParam("subMerchantId")]
        //[JsonProperty("subMerchantId")]
        //public string SubMerchantId { get; set; }

        ///// <summary>
        ///// 子商户商品总额
        ///// </summary>
        //[HttpParam("subOrderAmount")]
        //[JsonProperty("subOrderAmount")]
        //public int SubOrderAmount { get; set; }
    }

}
