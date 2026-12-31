using Mc.PayCenter.Entity;
using Mc.PayCenter.Entity.Pay;

namespace Mc.PayCenter.SDK.CmbPay
{
    public class CmbNoSecPayParams : ICmbRequestData
    {
        /// <summary>
        /// 请求时间,格式：yyyyMMddHHmmss 商户发起该请求的当前时间，精确到秒
        /// </summary>
        [HttpParam("dateTime")]
        public string dateTime { get; set; }

        /// <summary>
        /// 交易码，固定为CMSK
        /// </summary>
        [HttpParam("txCode")]
        public string txCode { get; set; }
        /// <summary>
        /// 分行号，4位数字
        /// </summary>
        [HttpParam("branchNo")]
        public string branchNo { get; set; }

        /// <summary>
        /// 商户号，6位数字
        /// </summary>
        [HttpParam("merchantNo")]
        public string merchantNo { get; set; }

        /// <summary>
        /// 订单号(商户交易请求流水号)
        /// </summary>
        [HttpParam("merchantSerialNo")]
        public string merchantSerialNo { get; set; }
        /// <summary>
        /// 客户协议号
        /// </summary>
        [HttpParam("agrNo")]
        public string agrNo { get; set; }
        /// <summary>
        /// 币种，目前只支持人民币，固定为 RMB
        /// </summary>
        [HttpParam("currency")]
        public string currency { get; set; }
        /// <summary>
        /// 交易金额，以分为单位
        /// </summary>
        [HttpParam("amount")]
        public string amount { get; set; }
        /// <summary>
        /// 交易摘要
        /// </summary>
        [HttpParam("trnAbs")]
        public string trnAbs { get; set; }
        /// <summary>
        /// 商户接收成功支付结果通知的地址
        /// </summary>
        [HttpParam("noticeUrl")]
        public string noticeUrl { get; set; }
        void ICmbRequestData.AssembleData<TOrder>(CmbPayAccount account, TOrder _order)
        {
            PaymentOrder order = _order as PaymentOrder;
            var now = System.DateTime.Now;
            dateTime = now.ToString("yyyyMMddHHmmss");
            txCode = "CMSK";
            branchNo = account.BranchNo;
            merchantNo = account.MerchantNo;
            merchantSerialNo = order.Id;
            string _userid = order.UserId.ToString();//为了可以让未登录的用户使用招行一网通情况
            if (order.UserId == 0)
            {
                _userid = Guid.NewGuid().ToString("N").Substring(0, 20); ;
            }
            agrNo = "CMB" + order.MallId + _userid;
            currency = "RMB";
            amount = Convert.ToInt64(order.Amount * 100).ToString();
            trnAbs = order.OrderDes;
            noticeUrl= Util.GlobalConfigContainerUtil.Instance().CmbNoSecPayNoticeUrl;
        }
    }
}
