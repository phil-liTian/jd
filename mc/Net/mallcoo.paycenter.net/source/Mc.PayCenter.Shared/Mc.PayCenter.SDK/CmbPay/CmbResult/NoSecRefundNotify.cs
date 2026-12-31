using Mc.PayCenter.Enum;
using Mc.PayCenter.SDK.McNotify;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.PayCenter.SDK.CmbPay
{
    public class CmbNoSecRefundNotify : IRefundNotify
    {

        /// <summary>
        /// 接口版本号,固定为”1.0”
        /// </summary>
        [HttpParam("version")]
        public string version { get; set; }

        /// <summary>
        /// 	参数编码,固定为UTF-8
        /// </summary>
        [HttpParam("charset")]
        public string charset { get; set; }

        /// <summary>
        /// 	报文签名,使用商户支付密钥对rspData内的数据进行验签
        /// </summary>
        [HttpParam("sign")]
        public string sign { get; set; }

        /// <summary>
        /// 签名算法,固定为”SHA-256”
        /// </summary>
        [HttpParam("signType")]
        public string signType { get; set; }

        /// <summary>
        /// 应答数据
        /// </summary>
        [HttpParam("noticeData")]
        public CmbNoSecRefundNoticeEntity noticeData { get; set; }

        public RefundNotify ToNotify()
        {
            return new RefundNotify()
            {
                TimeEnd = DateTime.ParseExact(noticeData.dateTime, "yyyyMMddHHmmss", System.Globalization.CultureInfo.CurrentCulture),
                Buyer = "",
                RefundAmount =Convert.ToDecimal(noticeData.settleAmount),
                RefundNo = noticeData.bankSerialNo,
                TransactionId = noticeData.bankSerialNo,
            };
        }
        public string GetOutTradeNo()
        {
            return this.noticeData.merchantSerialNo;
        }

        public decimal GetAmount()
        {
            return Convert.ToDecimal(noticeData.amount);
        }
    }

    public class CmbNoSecRefundNoticeEntity
    {
        /// <summary>
        /// 
        /// </summary>
        [HttpParam("dateTime")]
        public string dateTime { get; set; }

        /// <summary>
        /// 处理结果返回码SUC0000：请求处理成功,其他：请求处理失败
        /// </summary>
        [HttpParam("rspCode")]
        public string rspCode { get; set; }
        /// <summary>
        /// 结果描述信息
        /// </summary>
        [HttpParam("rspMsg")]
        public string rspMsg { get; set; }
        /// <summary>
        /// 通知类型，本接口固定为BKDB
        /// </summary>
        [HttpParam("noticeType")]
        public string noticeType { get; set; }
        /// <summary>
        /// 通知序号
        /// </summary>
        [HttpParam("noticeSerialNo")]
        public string noticeSerialNo { get; set; }
        /// <summary>
        ///商户分行号，4位数字 
        /// </summary>
        [HttpParam("branchNo")]
        public string branchNo { get; set; }
        /// <summary>
        /// 商户号，6位数字
        /// </summary>
        [HttpParam("merchantNo")]
        public string merchantNo { get; set; }

        /// <summary>
        /// 回调地址，收、退款交易填写的结果通知地址，即noticeUrl参数的内容
        /// </summary>
        [HttpParam("noticeUrl")]
        public string noticeUrl { get; set; }

        /// <summary>
        /// 回调方法，固定为POST
        /// </summary>
        [HttpParam("httpMethod")]
        public string httpMethod { get; set; }
        /// <summary>
        /// 商户交易请求流水号，全局唯一
        /// </summary>
        [HttpParam("merchantSerialNo")]
        public string merchantSerialNo { get; set; }
        /// <summary>
        /// 银行处理该请求的流水号
        /// </summary>
        [HttpParam("bankSerialNo")]
        public string bankSerialNo { get; set; }
        /// <summary>
        /// 客户签约的协议号
        /// </summary>
        [HttpParam("agrNo")]
        public string agrNo { get; set; }

        /// <summary>
        /// 交易金额，以元为单位
        /// </summary>
        [HttpParam("amount")]
        public string amount { get; set; }
        /// <summary>
        /// 手续费金额，以元为单位
        /// </summary>
        [HttpParam("fee_amt")]
        public string fee_amt { get; set; }
        /// <summary>
        /// 	交易卡类型02 本行借记卡03 本行信用卡08 他行借记卡09 他行信用卡
        /// </summary>
        [HttpParam("cardType")]
        public string cardType { get; set; }
        /// <summary>
        /// 实退金额, 以元为单位
        /// </summary>
        [HttpParam("settleAmount")]
        public string settleAmount { get; set; }
        /// <summary>
        /// 优惠金额，以元为单位
        /// </summary>
        [HttpParam("discountAmount")]
        public string discountAmount { get; set; }
        /// <summary>
        /// 银行账务日期（YYYYMMDD），用于商户与银行对账
        /// </summary>
        [HttpParam("settleDate")]
        public string settleDate { get; set; }    
    }
}
