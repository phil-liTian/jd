using Mc.PayCenter.Entity;
using Mc.PayCenter.Entity.Pay;
using Newtonsoft.Json;

namespace Mc.PayCenter.SDK.JdPay.Models
{
    public class JdPayRequest : JdPayBase
    {
        /// <summary>
        /// 商户号
        /// </summary>
        [HttpParam("merchant")]
        [JsonProperty("merchant")]
        public string Merchant { get; set; }

        /// <summary>
        /// 交易流水号
        /// </summary>
        [HttpParam("tradeNum")]
        [JsonProperty("tradeNum")]
        public string TradeNum { get; set; }

        /// <summary>
        /// 交易名称
        /// </summary>
        [HttpParam("tradeName")]
        [JsonProperty("tradeName")]
        public string TradeName { get; set; }

        /// <summary>
        /// 交易时间
        /// </summary>
        [HttpParam("tradeTime")]
        [JsonProperty("tradeTime")]
        public string TradeTime { get; set; }

        /// <summary>
        /// 交易金额
        /// </summary>
        [HttpParam("amount")]
        [JsonProperty("amount")]
        public string Amount { get; set; }

        /// <summary>
        /// 订单类型
        /// </summary>
        [HttpParam("orderType")]
        [JsonProperty("orderType")]
        public string OrderType { get; set; }

        /// <summary>
        /// 货币种类
        /// </summary>
        [HttpParam("currency")]
        [JsonProperty("currency")]
        public string Currency { get; set; }

        /// <summary>
        /// 支付成功跳转路径
        /// </summary>
        [HttpParam("callbackUrl")]
        [JsonProperty("callbackUrl")]
        public string CallbackUrl { get; set; }

        /// <summary>
        /// 异步通知页 面地址
        /// </summary>
        [HttpParam("notifyUrl")]
        [JsonProperty("notifyUrl")]
        public string NotifyUrl { get; set; }

        /// <summary>
        /// 用户账号
        /// </summary>
        [HttpParam("userId")]
        [JsonProperty("userId")]
        public string UserId { get; set; }

        /// <summary>
        /// 订单失效时长
        /// </summary>
        [HttpParam("expireTime")]
        [JsonProperty("expireTime")]
        public string ExpireTime { get; set; }

        /// <summary>
        /// 商品信息
        /// </summary>
        [HttpParam("goodsInfo")]
        [JsonProperty("goodsInfo")]
        public string GoodsInfo { get; set; }

        /// <summary>
        /// 通道业务类型
        /// </summary>
        [HttpParam("bizTp")]
        [JsonProperty("bizTp")]
        public string BizTp { get; set; }


        /// <summary>
        /// 风控信息
        /// </summary>
        [HttpParam("riskInfo")]
        [JsonProperty("riskInfo")]

        public string RiskInfo { get; set; }
        /// <summary>
        /// 商户备注
        /// </summary>
        [HttpParam("note")]
        [JsonProperty("note")]
        public string Note { get; set; }


        public JdPayRequest()
        {
            OrderType = "1";//0-实物，1-虚拟
            BizTp = "100002";//参考接口文档，写个固定值
            Currency = "CNY";
        }

        public override void InitOrder(object order, JdPayAccount account)
        {
            var pOrder = order as PaymentOrder;
            if (pOrder == null)
                throw new Exception("订单数据异常");
            Merchant = account.MchId;
            TradeNum = pOrder.Id;
            TradeName = pOrder.OrderDes;
            TradeTime = pOrder.CreateTime.ToString("yyyyMMddHHmmss");
            Amount = ((int)(pOrder.Amount * 100)).ToString();
            ExpireTime = ((long)Math.Ceiling((pOrder.ExpireTime - DateTime.Now).TotalSeconds)).ToString();
            UserId = pOrder.UserId == 0 ? Guid.NewGuid().ToString() : "JDMC" + pOrder.UserId ;
            var goods = new List<GoodsInfo>()
            {
                new GoodsInfo()
                {
                    Id = Guid.NewGuid().ToString().Replace("_",""),
                    Name = pOrder.OrderDes,
                    Num = 1,
                    Price = (long)(pOrder.Amount * 100),
                    Type = "GT02"
                }
            };
            GoodsInfo = JsonConvert.SerializeObject(goods);
            NotifyUrl = Util.GlobalConfigContainerUtil.Instance().JdPayNotifyUrl + "?orderId=" + pOrder.Id;
            CallbackUrl = string.IsNullOrEmpty(pOrder.ReturnUrl) ? Util.GlobalConfigContainerUtil.Instance().JdPayResultUrl.Replace("{mid}", pOrder.MallId.ToString()) + pOrder.Id : pOrder.ReturnUrl;
            var jdNote= new JdNote
            {
                NotGuidePwd = true,
            };
            Note = JsonConvert.SerializeObject(jdNote);
        }
    }

    /// <summary>
    /// 风控信息
    /// </summary>
    public class JdRiskInfo
    {
        /// <summary>
        /// 停车地点
        /// </summary>
        [JsonProperty("parkPlace")]
        public string ParkPlace { get; set; }
        /// <summary>
        /// 停车时长
        /// </summary>
        [JsonProperty("parkDuration")]
        public string ParkDuration { get; set; }
    }

    /// <summary>
    /// 商户备注信息
    /// </summary>
    public class JdNote
    {
        /// <summary>
        /// 不设置支付密码
        /// </summary>
        [JsonProperty("notGuidePwd")]
        public bool NotGuidePwd { get; set; }
    }

}
