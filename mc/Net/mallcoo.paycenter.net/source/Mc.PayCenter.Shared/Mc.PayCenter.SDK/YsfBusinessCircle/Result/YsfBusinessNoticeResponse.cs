using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.PayCenter.SDK
{

    /// <summary>
    /// 云闪付交易通知
    /// </summary>
    public class YsfTradeNoticeData
    {
        /// <summary>
        ///  开放平台接入方标识
        /// </summary>
        [HttpParam("appId")]
        public string appId { get; set; }

        /// <summary>
        /// 云闪付用户标识
        /// </summary>
        [HttpParam("openId")]
        public string openId { get; set; }

        /// <summary>
        /// 生成签名的时间戳
        /// </summary>
        [HttpParam("timestamp")]
        public string timestamp { get; set; }
        /// <summary>
        /// 签名值
        /// </summary>
        [HttpParam("signature",false)]
        public string signature { get; set; }
        /// <summary>
        /// 生成签名的随机串
        /// </summary>
        [HttpParam("nonceStr")]
        public string nonceStr { get; set; }

        /// <summary>
        ///  事件类型，MEMBER_PAYBONUS_DEAL
        /// </summary>
        [HttpParam("eventType")]
        public string eventType { get; set; }

        /// <summary>
        /// 代理机构标识码
        /// </summary>
        [HttpParam("acqInsCode")]
        public string acqInsCode { get; set; }

        /// <summary>
        /// 生成签名的时间戳
        /// </summary>
        [HttpParam("forInsCode")]
        public string forInsCode { get; set; }

        /// <summary>
        /// 系统跟踪号
        /// </summary>
        [HttpParam("traceNo")]
        public string traceNo { get; set; }


        /// <summary>
        ///  开放平台接入方标识
        /// </summary>
        [HttpParam("txnTime")]
        public string txnTime { get; set; }

        /// <summary>
        /// 订单金额
        /// </summary>
        [HttpParam("txnAmt")]
        public string txnAmt { get; set; }

        /// <summary>
        /// 实付金额
        /// </summary>
        [HttpParam("settleAmt")]
        public string settleAmt { get; set; }

        /// <summary>
        /// 商户代码
        /// </summary>
        [HttpParam("merId")]
        public string merId { get; set; }

        /// <summary>
        ///  商户订单号
        /// </summary>
        [HttpParam("orderId")]
        public string orderId { get; set; }

        /// <summary>
        /// 代理机构标识码
        /// </summary>
        [HttpParam("reserved")]
        public string reserved { get; set; }

        /// <summary>
        /// 商业综合体代码
        /// </summary>
        [HttpParam("bizcircleId")]
        public string bizcircleId { get; set; }

        /// <summary>
        /// 商业综合体名称
        /// </summary>
        [HttpParam("bizcircleName")]
        public string bizcircleName { get; set; }

        /// <summary>
        /// 商业综合体代码
        /// </summary>
        [HttpParam("bizcircleStoreId")]
        public string bizcircleStoreId { get; set; }

        /// <summary>
        /// 品牌门店编码
        /// </summary>
        [HttpParam("bizcircleStoreNm")]
        public string bizcircleStoreNm { get; set; }

        /// <summary>
        /// 终端号
        /// </summary>
        [HttpParam("termId")]
        public string termId { get; set; }
    }


    /// <summary>
    /// 云闪付交易退款通知参数
    /// </summary>
    public class YsfTradeNoticeRefundData
    {
        /// <summary>
        ///  开放平台接入方标识
        /// </summary>
        [HttpParam("appId")]
        public string appId { get; set; }

        /// <summary>
        /// 云闪付用户标识
        /// </summary>
        [HttpParam("openId")]
        public string openId { get; set; }

        /// <summary>
        /// 生成签名的时间戳
        /// </summary>
        [HttpParam("timestamp")]
        public string timestamp { get; set; }

        /// <summary>
        /// 生成签名的随机串
        /// </summary>
        [HttpParam("nonceStr")]
        public string nonceStr { get; set; }

        /// <summary>
        /// 签名值
        /// </summary>
        [HttpParam("signature", false)]
        public string signature { get; set; }

        /// <summary>
        ///  事件类型，MEMBER_PAYBONUS_DEAL
        /// </summary>
        [HttpParam("eventType")]
        public string eventType { get; set; }

        /// <summary>
        /// 代理机构标识码
        /// </summary>
        [HttpParam("acqInsCode")]
        public string acqInsCode { get; set; }

        /// <summary>
        /// 生成签名的时间戳
        /// </summary>
        [HttpParam("forInsCode")]
        public string forInsCode { get; set; }

        /// <summary>
        /// 系统跟踪号
        /// </summary>
        [HttpParam("traceNo")]
        public string traceNo { get; set; }


        /// <summary>
        ///  开放平台接入方标识
        /// </summary>
        [HttpParam("txnTime")]
        public string txnTime { get; set; }

        /// <summary>
        /// 订单金额
        /// </summary>
        [HttpParam("txnAmt")]
        public string txnAmt { get; set; }

        /// <summary>
        /// 实付金额
        /// </summary>
        [HttpParam("settleAmt")]
        public string settleAmt { get; set; }

        /// <summary>
        /// 商户代码
        /// </summary>
        [HttpParam("merId")]
        public string merId { get; set; }

        /// <summary>
        ///  商户订单号
        /// </summary>
        [HttpParam("orderId")]
        public string orderId { get; set; }

        /// <summary>
        /// 代理机构标识码
        /// </summary>
        [HttpParam("reserved")]
        public string reserved { get; set; }

        /// <summary>
        /// 商业综合体代码
        /// </summary>
        [HttpParam("bizcircleId")]
        public string bizcircleId { get; set; }

        /// <summary>
        /// 商业综合体名称
        /// </summary>
        [HttpParam("bizcircleName")]
        public string bizcircleName { get; set; }

        /// <summary>
        /// 商业综合体代码
        /// </summary>
        [HttpParam("bizcircleStoreId")]
        public string bizcircleStoreId { get; set; }

        /// <summary>
        /// 品牌门店编码
        /// </summary>
        [HttpParam("bizcircleStoreNm")]
        public string bizcircleStoreNm { get; set; }

        /// <summary>
        /// 终端号
        /// </summary>
        [HttpParam("termId")]
        public string termId { get; set; }


        #region  退款相关
        /// <summary>
        /// 原始交易日期时间
        /// </summary>
        [HttpParam("origtxnTime")]
        public string origtxnTime { get; set; }

        /// <summary>
        /// 原交易订单号
        /// </summary>
        [HttpParam("origorderId")]
        public string origorderId { get; set; }
        /// <summary>
        /// 原始系统跟踪号
        /// </summary>
        [HttpParam("origtraceNo")]
        public string origtraceNo { get; set; }

        /// <summary>
        /// 原始发送机构标识码
        /// </summary>
        [HttpParam("origforInsCode")]
        public string origforInsCode { get; set; }

        /// <summary>
        /// 原始代理机构标识码
        /// </summary>
        [HttpParam("origacqInsCode")]
        public string origacqInsCode { get; set; }

        #endregion

    }
}
