using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.PayCenter.SDK.CmbPay
{
    public class NoSecRefundResult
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
        /// 商户交易请求流水号
        /// </summary>
        [HttpParam("merchantSerialNo")]
        public string merchantSerialNo { get; set; }
        /// <summary>
        ///银行的退款流水号
        /// </summary>
        [HttpParam("bankSerialNo")]
        public string bankSerialNo { get; set; }

        /// <summary>
        ///客户签约的协议号
        /// </summary>
        [HttpParam("agrNo")]
        public string agrNo { get; set; }

        /// <summary>
        ///交易金额，以元为单位
        /// </summary>
        [HttpParam("amount")]
        public string amount { get; set; }

        /// <summary>
        /// 实退金额，以元为单位,格式：xxxx.xx
        /// </summary>
        [HttpParam("settleAmount")]
        public string settleAmount { get; set; }
        /// <summary>
        /// 退回优惠金额,格式：xxxx.xx
        /// </summary>
        [HttpParam("discountAmount")]
        public string discountAmount { get; set; }

        /// <summary>
        /// 手续费金额，以元为单位
        /// </summary>
        [HttpParam("fee_amt")]
        public string fee_amt { get; set; }

        /// <summary>
        /// 银行账务日期（YYYYMMDD），用于商户与银行对账
        /// </summary>
        [HttpParam("settleDate")]
        public string settleDate { get; set; }

        /// <summary>
        /// 交易卡类型(02 本行借记卡 03 本行信用卡 08 他行借记卡 09 他行信用卡)
        /// </summary>
        [HttpParam("card_type")]
        public string card_type { get; set; }






    }
}
