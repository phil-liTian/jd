using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.PayCenter.SDK
{
    /// <summary>
    /// 银联商务全民付统一下单参数
    /// </summary>
    public class QmfPayResponse:QmfResponseBase
    {
        /// <summary>
        /// 商户订单号min = 6max = 32
        /// </summary>
        [HttpParam("merOrderId")]
        [JsonProperty("merOrderId")]
        public string MerOrderId { get; set; }
        /// <summary>
        ///商户名称 
        /// </summary>
        [HttpParam("merName")]
        [JsonProperty("merName")]
        public string MerName { get; set; }
        /// <summary>
        /// 平台流水号
        /// </summary>
        [HttpParam("seqId")]
        [JsonProperty("seqId")]
        public string SeqId { get; set; }
        /// <summary>
        /// 清分ID
        /// </summary>
        [HttpParam("settleRefId")]
        [JsonProperty("settleRefId")]
        public string SettleRefId { get; set; }
        /// <summary>
        /// 交易状态
        /// </summary>
        [HttpParam("status")]
        [JsonProperty("status")]
        public string Status { get; set; }
        /// <summary>
        /// 支付总金额
        /// </summary>
        [HttpParam("totalAmount")]
        [JsonProperty("totalAmount")]
        public int TotalAmount { get; set; }
        /// <summary>
        /// 第三方订单号
        /// </summary>
        [HttpParam("targetOrderId")]
        [JsonProperty("targetOrderId")]
        public string TargetOrderId { get; set; }
        /// <summary>
        /// 目标平台代码
        /// </summary>
        [HttpParam("targetSys")]
        [JsonProperty("targetSys")]
        public string TargetSys { get; set; }

        /// <summary>
        /// 目标平台的状态
        /// </summary>
        [HttpParam("targetStatus")]
        [JsonProperty("targetStatus")]
        public string TargetStatus { get; set; }
        /// <summary>
        /// 小程序支付用的请求报文，带有签名信息
        /// </summary>
        [HttpParam("miniPayRequest")]
        [JsonProperty("miniPayRequest")]
        public QmfMiniPayRequest MiniPayRequest { get; set; }
        /// <summary>
        /// 支付渠道商户号
        /// </summary>
        [HttpParam("targetMid")]
        [JsonProperty("targetMid")]
        public string TargetMid { get; set; }
        /// <summary>
        /// 营销联盟优惠金额
        /// </summary>
        [HttpParam("yxlmAmount")]
        [JsonProperty("yxlmAmount")]
        public int YxlmAmount { get; set; }

    }


    /// <summary>
    /// 小程序支付请求
    /// </summary>
    public class QmfMiniPayRequest
    {
        /// <summary>
        /// 时间戳
        /// </summary>
        [HttpParam("timestamp")]
        [JsonProperty("timestamp")]
        public string TimeStamp { get; set; }
        /// <summary>
        /// 
        /// </summary>
        [HttpParam("package")]
        [JsonProperty("package")]
        public string Package { get; set; }

        /// <summary>
        /// 支付签名
        /// </summary>
        [HttpParam("paySign")]
        [JsonProperty("paySign")]
        public string PaySign { get; set; }
        /// <summary>
        /// appid
        /// </summary>
        [HttpParam("appid")]
        [JsonProperty("appid")]
        public string AppId { get; set; }

        /// <summary>
        /// 签名类型
        /// </summary>
        [HttpParam("signType")]
        [JsonProperty("signType")]
        public string SignType { get; set; }
        /// <summary>
        /// 随机字符串
        /// </summary
        [HttpParam("noncestr")]
        [JsonProperty("noncestr")]
        public string NoceStr { get; set; }
    }
}
