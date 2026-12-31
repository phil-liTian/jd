using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.PayCenter.SDK.UmsPay.Contract
{
    public class UmsMinPayReponse
    {
        /// <summary>
        ///平台错误码
        /// </summary>
        [HttpParam("errCode")]
        [JsonProperty("errCode")]
        public string ErrCode { get; set; }
        /// <summary>
        ///平台错误信息
        /// </summary>
        [HttpParam("errMsg")]
        [JsonProperty("errMsg")]
        public string ErrMsg { get; set; }
        /// <summary>
        /// 消息ID，原样返回  max =64
        /// </summary>
        [HttpParam("msgId")]
        [JsonProperty("msgId")]
        public string MsgId { get; set; }
        /// <summary>
        /// 消息类型 WXPay.jsPay:微信公众号支付
        ///trade.jsPay:支付宝
        ///qmf.jspay:全民付
        ///qmf.webPay:无卡
        ///WXPay.h5Pay：微信H5支付
        /// </summary>
        [HttpParam("msgType")]
        [JsonProperty("msgType")]
        public string MsgType { get; set; }

        /// <summary>
        /// 消息来源
        /// </summary>
        [HttpParam("msgSrc")]
        [JsonProperty("msgSrc")]
        public string MsgSrc { get; set; }
        /// <summary>
        /// 请求系统预留字段 max=255
        /// </summary>
        [HttpParam("srcReserve")]
        [JsonProperty("srcReserve")]
        public string SrcReserve { get; set; }
        /// <summary>
        /// 报文请求时间，格式yyyy-MM-dd HH:mm:ss
        /// </summary>
        [HttpParam("responseTimestamp")]
        [JsonProperty("responseTimestamp")]
        public string ResponseTimestamp { get; set; }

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
        /// 商户号
        /// </summary>
        [HttpParam("mid")]
        [JsonProperty("mid")]
        public string Mid { get; set; }
        /// <summary>
        /// 终端号
        /// </summary>
        [HttpParam("tid")]
        [JsonProperty("tid")]
        public string Tid { get; set; }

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
        public MiniPayRequest MiniPayRequest { get; set; }
        /// <summary>
        /// 报文签名
        /// </summary>
        [HttpParam("sign")]
        [JsonProperty("sign")]
        public string Sign { get; set; }
        /// <summary>
        /// 签名算法
        /// </summary>
        [HttpParam("signType")]
        [JsonProperty("signType")]
        public string SignType { get; set; }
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
    public class MiniPayRequest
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
