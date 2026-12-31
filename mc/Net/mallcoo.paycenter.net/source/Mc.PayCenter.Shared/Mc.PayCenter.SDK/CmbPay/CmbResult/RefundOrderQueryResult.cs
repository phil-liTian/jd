using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.PayCenter.SDK.CmbPay
{
    /// <summary>
    /// 退款查询结果
    /// </summary>
    public class RefundOrderQueryResult
    {
        /// <summary>
        /// 
        /// </summary>
        [HttpParam("rspCode")]
        public string rspCode { get; set; }

        /// <summary>
        /// 
        /// </summary>
        [HttpParam("rspMsg")]
        public string rspMsg { get; set; }

        /// <summary>
        /// 
        /// </summary>
        [HttpParam("dateTime")]
        public string dateTime { get; set; }

        /// <summary>
        /// 
        /// </summary>
        public string dataCount { get; set; }

        /// <summary>
        /// 记录数据
        /// </summary>
        [HttpParam("dataList")]
        public string dataList { get; set; }


    }

    public class RefundOrderQueryResultEntity
    {
        /// <summary>
        /// 
        /// </summary>
        [HttpParam("branchNo")]
        public string branchNo { get; set; }

        /// <summary>
        /// 
        /// </summary>
        [HttpParam("merchantNo")]
        public string merchantNo { get; set; }

        /// <summary>
        /// 
        /// </summary>
        [HttpParam("date")]
        public string date { get; set; }

        /// <summary>
        /// 
        /// </summary>
        [HttpParam("orderNo")]
        public string orderNo { get; set; }

        /// <summary>
        /// 银行退款流水号
        /// </summary>
        [HttpParam("bankSerialNo")]
        public string bankSerialNo { get; set; }

        /// <summary>
        /// 商户退款流水号
        /// </summary>
        [HttpParam("merchantSerialNo")]
        public string merchantSerialNo { get; set; }

        /// <summary>
        /// 210：已直接退款 219：直接退款已受理 240：已授权退款 249：授权退款已受理
        /// </summary>
        [HttpParam("orderStatus")]
        public string orderStatus { get; set; }


        /// <summary>
        /// 币种
        /// </summary>
        [HttpParam("currency")]
        public string currency { get; set; }

        /// <summary>
        /// 退款金额
        /// </summary>
        [HttpParam("amount")]
        public string amount { get; set; }

        /// <summary>
        /// 费用金额
        /// </summary>
        [HttpParam("fee")]
        public string fee { get; set; }

        /// <summary>
        /// 银行受理日期
        /// </summary>
        [HttpParam("acceptDate")]
        public string acceptDate { get; set; }

        /// <summary>
        /// 银行受理时间
        /// </summary>
        [HttpParam("acceptTime")]
        public string acceptTime { get; set; }
        /// <summary>
        /// 银行处理日期
        /// </summary>
        [HttpParam("bankDate")]

        public string bankDate { get; set; }

        /// <summary>
        /// 银行处理时间
        /// </summary>
        [HttpParam("bankTime")]
        public string bankTime { get; set; }

        /// <summary>
        /// 退款描述
        /// </summary>
        [HttpParam("desc")]
        public string desc { get; set; }

        /// <summary>
        /// 实际退款金额
        /// </summary>
        [HttpParam("settleAmount")]
        public string settleAmount { get; set; }
        /// <summary>
        /// 退回优惠金额
        /// </summary>
        [HttpParam("discountAmount")]
        public string discountAmount { get; set; }
    }
}
