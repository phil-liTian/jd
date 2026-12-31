using Mc.PayCenter.Entity;
using Mc.PayCenter.Entity.Pay;
using Mc.PayCenter.SDK.PayUtil;
using Mc.PayCenter.Util;
using Newtonsoft.Json;
using System.Text;
using System.Web;

namespace Mc.PayCenter.SDK
{
    /// <summary>
    /// 银联商务全民付移动支付下单请求参数
    /// </summary>
    public class QmfPayRequest: QmfRequestBase
    {
        /// <summary>
        /// 商户订单号min = 6max = 32
        /// </summary>
        [HttpParam("merOrderId")]
        [JsonProperty("merOrderId")]
        public string MerOrderId { get; set; }

        ///// <summary>
        ///// 商品信息列表
        ///// </summary>
        //[HttpParam("goods")]
        //[JsonProperty("goods")]
        //public List<QmfGood> Goods { get; set; }
        /// <summary>
        /// 商户附加数据max = 255
        /// </summary>
        [HttpParam("attachedData")]
        [JsonProperty("attachedData")]
        public string AttachedData { get; set; }

        [HttpParam("expireTime")]
        [JsonProperty("expireTime")]
        public string ExpireTime { get; set; }

        /// <summary>
        /// 商品标记max = 32，用于优惠活动
        /// </summary>
        //[HttpParam("goodsTag")]
        //[JsonProperty("goodsTag")]
        //public string GoodsTag { get; set; }

        /// <summary>
        ///商品交易单号
        /// </summary>
        //[HttpParam("goodsTradeNo")]
        //[JsonProperty("goodsTradeNo")]
        //public string GoodsTradeNo { get; set; }


        /// <summary>
        /// 账单描述max = 255
        /// </summary>
        [HttpParam("orderDesc")]
        [JsonProperty("orderDesc")]
        public string OrderDes { get; set; }
        ///// <summary>
        ///// 订单原始金额，单位分，用于记录前端系统打折前的金额 
        ///// </summary>
        //[HttpParam("originalAmount")]
        //[JsonProperty("originalAmount")]
        //public int OriginalAmount { get; set; }

        /// <summary>
        /// 商品ID
        /// </summary>
        //[HttpParam("productId")]
        //[JsonProperty("productId")]
        //public string ProductId { get; set; }

        /// <summary>
        /// 支付总金额，单位分
        /// </summary>
        [HttpParam("totalAmount")]
        [JsonProperty("totalAmount")]
        public int TotalAmount { get; set; }

        /// <summary>
        /// 分账标记，若为true，则goods字段和subOrders字段不能同时为空；且secureTransaction字段上送false或不上送。
        /// </summary>
        //[HttpParam("divisionFlag")]
        //[JsonProperty("divisionFlag")]
        //public bool DivisionFlag { get; set; }

        /// <summary>
        /// 平台商户分账金额，单位分
        /// </summary>
        //[HttpParam("platformAmount")]
        //[JsonProperty("platformAmount")]
        //public int PlatformAmount { get; set; }

        /// <summary>
        /// 子订单信息
        /// </summary>
        //[HttpParam("subOrders")]
        //[JsonProperty("subOrders")]
        //public List<QmfSubOrder> SubOrders { get; set; }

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
        /// 订单展示页面
        /// </summary>
        //[HttpParam("showUrl")]
        //[JsonProperty("showUrl")]
        //public string ShowUrl { get; set; }

        /// <summary>
        ///标识是否是担保交易
        /// </summary>
        //[HttpParam("secureTransaction")]
        //[JsonProperty("secureTransaction")]
        //public string SecureTransaction { get; set; }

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
        //[HttpParam("userId")]
        //[JsonProperty("userId")]
        //public string UserId { get; set; }
        /// <summary>
        /// 交易类型(必传)
        /// </summary>
        [HttpParam("tradeType")]
        [JsonProperty("tradeType")]
        public string TradeType { get; set; }

        /// <summary>
        /// 是否需要限制信用卡支付
        /// </summary>
        //[HttpParam("limitCreditCard")]
        //[JsonProperty("limitCreditCard")]
        //public string LimitCreditCard { get; set; }
        ///// <summary>
        ///// 花呗分期数，仅支持3、6、12
        ///// </summary>
        //[HttpParam("installmentNumber")]
        //[JsonProperty("installmentNumber")]
        //public int InstallmentNumber { get; set; }
        /// <summary>
        /// 返佣字段
        /// </summary>
        //[HttpParam("retCommParams")]
        //[JsonProperty("retCommParams")]
        //public List<QmfRetCommParams> RetCommParams { get; set; }


        //[HttpParam("signType")]
        //[JsonProperty("signType")]
        //public string SignType { get; set; }
        /// <summary>
        /// 加载数据
        /// </summary>
        /// <param name="order"></param>
        /// <param name="account"></param>
        public QmfPayRequest(PaymentOrder order, QmfPayAccount account) : base(account)
        {
            MsgId = order.Id;
            //银联商户订单号最长长度为32
            MerOrderId = account.MsgSrcId + order.Id;
            InstMid = account.InstMid;
            AttachedData = account.Version.ToString();
            OrderDes = order.OrderDes;
            //OriginalAmount = (int)(order.Amount * 100);
            TotalAmount = (int)(order.Amount * 100);
            NotifyUrl = GlobalConfigContainerUtil.QmfNotifyUrl;
            ReturnUrl =order.ReturnUrl;
            ExpireTime = order.ExpireTime.ToString("yyyy-MM-dd HH:mm:ss");

            //银联商务，传入该参数后，异步通知时验签可能会报错。先不传
            //SrcReserve = order.Body;
            //Goods = new List<QmfGood>
            //{
            //    new QmfGood
            //    {
            //        Body = order.OrderDes,
            //        GoodsCategory = "1",
            //        GoodsId = "1",
            //        GoodsName = order.Body,
            //        Price = (int)(order.Amount*100),
            //        Quantity = 1,
            //    }
            //};
            SubAppId = account.WxAppID;
            TradeType = "MINI";
        }
        public string BuilderRequestString(string url)
        {
            //待请求参数数组
            var dic = TypeInfoUtil.GetParamDic(this);
            StringBuilder sbHtml = new StringBuilder();
            sbHtml.Append($"{url}?");
            foreach (var item in dic)
            {
                sbHtml.Append($"{item.Key}={UrlEncode(item.Value)}&");
            }
            return sbHtml.ToString().TrimEnd('&');
        }
        public string UrlEncode(string str)
        {
            StringBuilder builder = new StringBuilder();
            foreach (char c in str)
            {
                if (HttpUtility.UrlEncode(c.ToString()).Length > 1)
                {
                    builder.Append(HttpUtility.UrlEncode(c.ToString()).ToUpper());
                }
                else
                {
                    builder.Append(c);
                }
            }
            return builder.ToString();
        }
    }


    /// <summary>
    /// 返佣字段，目前支持支付宝渠道
    /// </summary>
    public class QmfRetCommParams
    {
        /// <summary>
        /// 扫码点餐字段
        /// </summary>
        public string foodOrderType { get; set; }
    }




    /// <summary>
    /// 子订单信息
    /// </summary>
    public class QmfSubOrder
    {
        /// <summary>
        ///子商户号
        /// </summary>
        [HttpParam("mid")]
        [JsonProperty("mid")]
        public string Mid { get; set; }
        /// <summary>
        /// 商户子订单号
        /// </summary>
        [HttpParam("merOrderId")]
        [JsonProperty("merOrderId")]
        public string MerOrderId { get; set; }
        /// <summary>
        /// 子商户分账金额
        /// </summary>
        [HttpParam("totalAmount")]
        [JsonProperty("totalAmount")]
        public int TotalAmount { get; set; }
    }


    /// <summary>
    /// 商品信息
    /// </summary>
    public class QmfGood
    {
        /// <summary>
        ///商品ID
        /// </summary>
        [HttpParam("goodsId")]
        [JsonProperty("goodsId")]
        public string GoodsId { get; set; }
        /// <summary>
        /// 商品名称
        /// </summary>
        [HttpParam("goodsName")]
        [JsonProperty("goodsName")]
        public string GoodsName { get; set; }
        /// <summary>
        /// 商品数量
        /// </summary>
        [HttpParam("quantity")]
        [JsonProperty("quantity")]
        public int Quantity { get; set; }
        /// <summary>
        /// 商品单价（分）
        /// </summary>
        [HttpParam("price")]
        [JsonProperty("price")]
        public int Price { get; set; }
        /// <summary>
        /// 商品分类
        /// </summary>
        [HttpParam("goodsCategory")]
        [JsonProperty("goodsCategory")]
        public string GoodsCategory { get; set; }
        /// <summary>
        /// 商品说明
        /// </summary>
        [HttpParam("body")]
        [JsonProperty("body")]
        public string Body { get; set; }

        /// <summary>
        /// 商品单位
        /// </summary>
        [HttpParam("unit")]
        [JsonProperty("unit")]
        public string Unit { get; set; }
        /// <summary>
        /// 商品折扣
        /// </summary>
        [HttpParam("discount")]
        [JsonProperty("discount")]
        public int Discount { get; set; }
        /// <summary>
        ///子商户号
        /// </summary>
        [HttpParam("subMerchantId")]
        [JsonProperty("subMerchantId")]
        public string SubMerchantId { get; set; }
        /// <summary>
        /// 商户子订单号
        /// </summary>
        [HttpParam("merOrderId")]
        [JsonProperty("merOrderId")]
        public string MerOrderId { get; set; }
        /// <summary>
        /// 子商户商品总额
        /// </summary>
        [HttpParam("subOrderAmount")]
        [JsonProperty("subOrderAmount")]
        public int SubOrderAmount { get; set; }
    }
}
