using Mc.PayCenter.Entity;
using Mc.PayCenter.Entity.Pay;
using Mc.PayCenter.Util;
using Newtonsoft.Json;

namespace Mc.PayCenter.SDK.JdNoSecPay.JdNoSecRequest
{
    public class JdNoSecPayParams: IJdRequestData
    {
        /// <summary>
        /// 协议号
        /// </summary>
        [HttpParam("agreementNo")]
        [JsonProperty("agreementNo")]
        public string AgreementNo { get; set; }

        /// <summary>
        /// 支付工具
        /// </summary>
        [HttpParam("payTool")]
        [JsonProperty("payTool")]
        public string PayTool { get; set; }
        /// <summary>
        /// 商户订单号
        /// </summary>
        [HttpParam("outTradeNo")]
        [JsonProperty("outTradeNo")]
        public string OutTradeNo { get; set; }
        /// <summary>
        /// 入款方二级商户号
        /// </summary>
        [HttpParam("inMerchantNo")]
        [JsonProperty("inMerchantNo")]
        public string InMerchantNo { get; set; }
        /// <summary>
        /// 入款方会员号
        /// </summary>
        [HttpParam("inCustomerNo")]
        [JsonProperty("inCustomerNo")]
        public string InCustomerNo { get; set; }
        /// <summary>
        /// 订单交易金额,单位：分，大于 0
        /// </summary>
        [HttpParam("tradeAmount")]
        [JsonProperty("tradeAmount")]
        public string TradeAmount { get; set; }
        /// <summary>
        /// 币种
        /// </summary>
        [HttpParam("currency")]
        [JsonProperty("currency")]
        public string Currency { get; set; }
        /// <summary>
        /// 订单摘要
        /// </summary>
        [HttpParam("tradeSubject")]
        [JsonProperty("tradeSubject")]
        public string TradeSubject { get; set; }
        /// <summary>
        /// 服务器通知地址
        /// </summary>
        [HttpParam("notifyUrl")]
        [JsonProperty("notifyUrl")]
        public string NotifyUrl { get; set; }
        /// <summary>
        /// 交易来源，账户代扣支持白条必须传值
        /// </summary>
        [HttpParam("tradeSource")]
        [JsonProperty("tradeSource")]
        public string TradeSource { get; set; }
        /// <summary>
        /// 账户代扣支持白条必须传值
        /// </summary>
        [HttpParam("categoryCode")]
        [JsonProperty("categoryCode")]
        public string CategoryCode { get; set; }

        /// <summary>
        /// 业务类型
        /// </summary>
        [HttpParam("bizTp")]
        [JsonProperty("bizTp")]
        public string BizTp { get; set; }

        /// <summary>
        /// 商品信息
        /// </summary>
        [HttpParam("goodsInfos")]
        [JsonProperty("goodsInfos")]
        public string GoodsInfos { get; set; }

        /// <summary>
        /// 风控信息
        /// </summary>
        [HttpParam("riskInfo")]
        [JsonProperty("riskInfo")]

        public string RiskInfo { get; set; }

        /// <summary>
        /// 收集数据
        /// </summary>
        /// <typeparam name="TOrder"></typeparam>
        /// <param name="account"></param>
        /// <param name="_order"></param>
        public void AssembleData<TOrder>(JdNoSecPayAccount account, TOrder _order)
        {
            PaymentOrder order = _order as PaymentOrder;
            PayTool = "COLL";
            Currency = "CNY";
            BizTp = "100006";
            InMerchantNo = account.MchId;
            InCustomerNo = account.MerId;
            OutTradeNo = order.Id;
            TradeAmount = ((int)(order.Amount * 100)).ToString();
            NotifyUrl = GlobalConfigContainerUtil.Instance().JdNoSecPayNoticeUrl;

            var goodsInfos = new List<JdNoSecGoodsInfo>()
            {
                new JdNoSecGoodsInfo()
                {
                    Name = order.OrderDes,
                    Num = 1,
                    Price = (long)(order.Amount * 100)
                }
            };
            GoodsInfos = JsonConvert.SerializeObject(goodsInfos);

            string _userid = order.UserId.ToString();//为了可以让未登录的用户使用京东免密支付
            if (order.UserId == 0)
            {
                _userid = Guid.NewGuid().ToString("N").Substring(0, 20); ;
            }
            AgreementNo = "";
            TradeSubject = order.OrderDes;

            if (!string.IsNullOrEmpty(account.CategoryCode))
            {
                TradeSource = "OUT";
                CategoryCode = account.CategoryCode;
            }
        }



        //public JdNoSecPayParams(PaymentOrder order, JdNoSecPayAccount account)
        //{
        //    PayTool = "COLL";
        //    Currency = "CNY";
        //    BizTp = "100006";
        //    InMerchantNo = account.MchId;
        //    InCustomerNo = account.MerId;
        //    OutTradeNo = order.Id;
        //    TradeAmount = ((int)(order.Amount * 100)).ToString();
        //    NotifyUrl = ConfigContainer.JdNoSecPayNoticeUrl;

        //    var goodsInfos = new List<JdNoSecGoodsInfo>()
        //    {
        //        new JdNoSecGoodsInfo()
        //        {
        //            Name = order.OrderDes,
        //            Num = 1,
        //            Price = (long)(order.Amount * 100)
        //        }
        //    };
        //    GoodsInfos = JsonConvert.SerializeObject(goodsInfos);

        //    string _userid = order.UserId.ToString();//为了可以让未登录的用户使用京东免密支付
        //    if (order.UserId == 0)
        //    {
        //        _userid = Guid.NewGuid().ToString("N").Substring(0, 20); ;
        //    }
        //    AgreementNo = "JDMC" + _userid;
        //    TradeSubject = order.OrderDes;
        //    TradeSource = "OUT";
        //    CategoryCode = "";
        //}
    }

    /// <summary>
    /// 风控信息
    /// </summary>
    public class RiskInfo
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
}
