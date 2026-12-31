using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.PayCenter.SDK.CmbPay
{
    /// <summary>
    /// 请求退款
    /// </summary>
    public class RefundResult
    {
        /// <summary>
        /// 处理结果,SUC0000：请求处理成功 其他：请求处理失败
        /// </summary>
        [HttpParam("rspCode")]
        public string rspCode { get; set; }

        /// <summary>
        /// 详细信息,请求处理失败时返回错误描述
        /// </summary>
        [HttpParam("rspMsg")]
        public string rspMsg { get; set; }

        /// <summary>
        /// 响应时间,银行返回该数据的时间  格式：yyyyMMddHHmmss
        /// </summary>
        [HttpParam("dateTime")]
        public string dateTime { get; set; }

        /// <summary>
        /// 	银行的退款流水号
        /// </summary>
        [HttpParam("bankSerialNo")]
        public string bankSerialNo { get; set; }

        /// <summary>
        /// 退款币种,固定为：“10”
        /// </summary>
        [HttpParam("currency")]
        public string currency { get; set; }

        /// <summary>
        /// 退款金额,格式：xxxx.xx
        /// </summary>
        [HttpParam("amount")]
        public string amount { get; set; }

        /// <summary>
        /// 银行的退款参考号
        /// </summary>
        [HttpParam("refundRefNo")]
        public string refundRefNo { get; set; }

        /// <summary>
        /// 退款受理日期 格式：yyyyMMdd
        /// </summary>
        [HttpParam("bankDate")]
        public string bankDate { get; set; }

        /// <summary>
        /// 退款受理时间  格式：HHmmss
        /// </summary>
        [HttpParam("bankTime")]
        public string bankTime { get; set; }

        /// <summary>
        /// 商户上送流水号
        /// </summary>
        [HttpParam("refundSerialNo")]
        public string refundSerialNo { get; set; }

        /// <summary>
        /// 实际退款金额,格式：xxxx.xx
        /// </summary>
        [HttpParam("settleAmount")]
        public string settleAmount { get; set; }

        /// <summary>
        /// 退回优惠金额,格式：xxxx.xx
        /// </summary>
        [HttpParam("discountAmount")]
        public string discountAmount { get; set; }


    }
}
