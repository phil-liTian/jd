using Mc.PayCenter.Entity;
using Mc.PayCenter.Entity.Pay;
using Mc.PayCenter.SDK.PayUtil;
using Newtonsoft.Json;
using System.Text;
using System.Web;

namespace Mc.PayCenter.SDK.UmsPay.Contract
{
    /// <summary>
    /// 银联商务下单请求参数
    /// </summary>
    public class UmsPayRequest : UmsRequestBase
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
        public List<Good> Goods { get; set; }
        /// <summary>
        /// 商户附加数据max = 255
        /// </summary>
        [HttpParam("attachedData")]
        [JsonProperty("attachedData")]
        public string AttachedData { get; set; }
        /// <summary>
        /// 账单描述max = 255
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
        /// 支付总金额，单位分
        /// </summary>
        [HttpParam("totalAmount")]
        [JsonProperty("totalAmount")]
        public int TotalAmount { get; set; }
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
        /// 系统ID
        /// </summary>
        [HttpParam("systemId")]
        [JsonProperty("systemId")]
        public string SystemId { get; set; }
        /// <summary>
        /// 业务应用类型
        /// （支付类型为微信H5支付时必传）
        ///用于苹app应用里值为IOS_SDK ；用于安卓app 应用里值为AND_SDK；用于手机网站，值为IOS_WAP 或AND_WAP
        /// </summary>
        [HttpParam("sceneType")]
        [JsonProperty("sceneType")]
        public string SceneType { get; set; }
        /// <summary>
        /// 应用名称 （支付类型为微信H5支付时必传）
        ///用于苹或安卓app 应用中，传分别 对应在 AppStore和安卓分发市场中的应用名（如：全民付）；用于手机网站，传对应的网站名（如：银联商务官网）
        /// </summary>
        [HttpParam("merAppName")]
        [JsonProperty("merAppName")]
        public string MerAppName { get; set; }
        /// <summary>
        /// 应用标识 （支付类型为微信H5支付时必传）
        ///用于苹果或安卓 app 应用中，苹果传 IOS 应用唯一标识(如： com.tencent.wzryIOS )
        ///安卓传包名(如： com.tencent.tmgp.sgame)
        ///如果是用于手机网站 ，传首页 URL 地址 , (如： https://m.jd.com )
        /// </summary>
        [HttpParam("merAppId")]
        [JsonProperty("merAppId")]
        public string MerAppId { get; set; }

        [HttpParam("expireTime")]
        [JsonProperty("expireTime")]
        public string ExpireTime { get; set; }

        public UmsPayRequest(PaymentOrder order, UmsWxPayAccount account) : base(account)
        {
            MsgId = order.Id;
            MerOrderId = account.MsgSrcId + order.Id;
            InstMid = account.InstMid;
            AttachedData = account.Version.ToString();
            OrderDes = order.OrderDes;
            OriginalAmount = (int)(order.Amount * 100);
            TotalAmount = (int)(order.Amount * 100);
            NotifyUrl = Util.GlobalConfigContainerUtil.Instance().UmsNotifyUrl;
            ReturnUrl = order.ReturnUrl;
            ExpireTime = order.ExpireTime.ToString("yyyy-MM-dd HH:mm:ss");
            //银联商务，传入该参数后，异步通知时验签可能会报错。先不传
            SrcReserve = order.Body;
            Goods = new List<Good>
            {
                new Good
                {
                    Body = order.OrderDes,
                    GoodsCategory = "1",
                    GoodsId = "1",
                    GoodsName = order.Body,
                    Price = ((int)(order.Amount*100)).ToString(),
                    Quantity = "1",
                }
            };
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

    public class Good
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
        public string Quantity { get; set; }
        /// <summary>
        /// 商品单价（分）
        /// </summary>
        [HttpParam("price")]
        [JsonProperty("price")]
        public string Price { get; set; }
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
    }
}
