using Mc.PayCenter.Entity;
using Mc.PayCenter.Entity.Pay;

namespace Mc.PayCenter.SDK.CmbPay
{
    public class NoSecRefundData : ICmbRequestData
    {
        /// <summary>
        /// 商户发起该请求的当前时间，精确到秒。 格式：yyyyMMddHHmmss
        /// </summary>
        [HttpParam("dateTime")]
        public string dateTime { get; set; }
        /// <summary>
        /// 交易码，固定为CMTK
        /// </summary>
        [HttpParam("txCode")]
        public string txCode { get; set; }

        /// <summary>
        /// 商户分行号，4位数字
        /// </summary>
        [HttpParam("branchNo")]
        public string branchNo { get; set; }

        /// <summary>
        /// 商户号，6位数字
        /// </summary>
        [HttpParam("merchantNo")]
        public string merchantNo { get; set; }

        /// <summary>
        /// 商户交易请求流水号,，全局唯一
        /// </summary>
        [HttpParam("merchantSerialNo")]
        public string merchantSerialNo { get; set; }


        /// <summary>
        /// 客户签约的协议号
        /// </summary>
        [HttpParam("agrNo")]
        public string agrNo { get; set; }

        /// <summary>
        /// 原商户交易日期YYYYMMDD
        /// </summary>
        [HttpParam("origDate")]
        public string origDate { get; set; }



        /// <summary>
        /// 原商户交易流水号
        /// </summary>
        [HttpParam("origMerchantSerialNo")]
        public string origMerchantSerialNo { get; set; }


        /// <summary>
        /// 原交易金额，以分为单位
        /// </summary>
        [HttpParam("origAmount")]
        public string origAmount { get; set; }

        /// <summary>
        /// 退款金额，以分为单位
        /// </summary>
        [HttpParam("amount")]
        public string amount { get; set; }

        /// <summary>
        /// 简要描述退款原因
        /// </summary>
        [HttpParam("trnAbs")]
        public string trnAbs { get; set; }
        /// <summary>
        /// 结果异步通知URL 
        /// </summary>
        [HttpParam("noticeUrl")]
        public string noticeUrl { get; set; }
        public void AssembleData<TOrder>(CmbPayAccount account, TOrder _order)
        {
            RefundOrder order = _order as RefundOrder;
            var now = System.DateTime.Now;
            dateTime = now.ToString("yyyyMMddHHmmss");
            txCode = "CMTKA";
            branchNo = account.BranchNo;
            merchantNo = account.MerchantNo;
            merchantSerialNo = order.Id;
            origDate = now.ToString("yyyyMMdd");
            origMerchantSerialNo = order.PayOrderId;
            origAmount = Convert.ToInt64(order.OrderAmount * 100).ToString();
            amount = Convert.ToInt64(order.RefundAmount*100).ToString();
            trnAbs = order.RefundDes;
            noticeUrl = Util.GlobalConfigContainerUtil.Instance().CmbNoSecRefundNoticeUrl;
            agrNo = "";

        }
    }
}
