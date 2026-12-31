using Mc.PayCenter.Entity;
using Mc.PayCenter.Entity.Pay;
using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.PayCenter.SDK.YunShanFuPay
{
    /// <summary>
    /// 云闪付小程序订单查询请求参数
    /// </summary>
    public class YunShanFuMinQueryData: YunShanFuBaseData
    {
        /// <summary>
        /// 产品类型
        /// </summary>
        [HttpParam("bizType")]
        [JsonProperty("bizType")]
        public string bizType { get; set; }
        /// <summary>
        /// 交易类型
        /// </summary>
        [HttpParam("txnType")]
        [JsonProperty("txnType")]
        public string txnType { get; set; }

        /// <summary>
        /// 交易子类
        /// </summary>
        [HttpParam("txnSubType")]
        [JsonProperty("txnSubType")]
        public string txnSubType { get; set; }
        /// <summary>
        /// 商户订单号
        /// </summary>
        [HttpParam("orderId")]
        [JsonProperty("orderId")]
        public string orderId { get; set; }

        /// <summary>
        /// 商户类别
        /// </summary>
        [HttpParam("merCatCode")]
        [JsonProperty("merCatCode")]
        public string merCatCode { get; set; }

        /// <summary>
        /// 商户简称
        /// </summary>
        [HttpParam("merAbbr")]
        [JsonProperty("merAbbr")]
        public string merAbbr { get; set; }

        /// <summary>
        /// 商户名称
        /// </summary>
        [HttpParam("merName")]
        [JsonProperty("merName")]
        public string merName { get; set; }
        /// <summary>
        /// 收单机构代码
        /// </summary>
        [HttpParam("acqInsCode")]
        [JsonProperty("acqInsCode")]
        public string acqInsCode { get; set; }
        /// <summary>
        ///证书ID
        /// </summary>
        [HttpParam("certId")]
        [JsonProperty("certId")]
        public string certId { get; set; }
        /// <summary>
        /// 渠道类型
        /// </summary>
        [HttpParam("channelType")]
        [JsonProperty("channelType")]
        public string channelType { get; set; }

        public YunShanFuMinQueryData(PaymentOrder order, YunShanFuPayAccount account) : base(account)
        {
            txnType = "00";
            txnSubType = "00";
            channelType = "07";//渠道类型
            bizType = "000000";
            txnTime = order.CreateTime.ToString("yyyyMMddHHmmss");
            orderId = order.Id;
            accessType = "0";
            orderId = order.Id;
            certId = Cert.SerialNumber;
        }
    }
}
