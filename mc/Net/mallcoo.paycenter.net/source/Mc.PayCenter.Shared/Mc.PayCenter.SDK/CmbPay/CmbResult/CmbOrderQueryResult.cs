namespace Mc.PayCenter.SDK.CmbPay
{
    public class CmbOrderQueryResult
    {
        /// <summary>
        /// 处理结果,SUC0000：请求处理成功  其他：请求处理失败
        /// </summary>
        [HttpParam("rspCode")]
        public string rspCode { get; set; }

        /// <summary>
        /// 详细信息,请求处理失败时返回错误描述
        /// </summary>
        [HttpParam("rspMsg")]
        public string rspMsg { get; set; }

        /// <summary>
        /// 响应时间,银行返回该数据的时间 格式：yyyyMMddHHmmss
        /// </summary>
        [HttpParam("dateTime")]
        public string dateTime { get; set; }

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
        /// 商户订单日期，格式：yyyyMMdd
        /// </summary>
        [HttpParam("date")]
        public string date { get; set; }

        /// <summary>
        /// 商户订单号
        /// </summary>
        [HttpParam("orderNo")]
        public string orderNo { get; set; }

        /// <summary>
        /// 银行的订单流水号
        /// </summary>
        [HttpParam("bankSerialNo")]
        public string bankSerialNo { get; set; }

        /// <summary>
        /// 交易币种,固定为：“10”
        /// </summary>
        [HttpParam("currency")]
        public string currency { get; set; }

        /// <summary>
        /// 订单金额,格式：xxxx.xx
        /// </summary>
        [HttpParam("orderAmount")]
        public string orderAmount { get; set; }

        /// <summary>
        /// 费用金额,格式：xxxx.xx
        /// </summary>
        [HttpParam("fee")]
        public string fee { get; set; }

        /// <summary>
        /// 银行受理日期,格式：yyyyMMdd
        /// </summary>
        [HttpParam("bankDate")]
        public string bankDate { get; set; }

        /// <summary>
        /// 银行受理时间,格式：HHmmss
        /// </summary>
        [HttpParam("bankTime")]
        public string bankTime { get; set; }

        /// <summary>
        /// 结算金额,格式：xxxx.xx
        /// </summary>
        [HttpParam("settleAmount")]
        public string settleAmount { get; set; }

        /// <summary>
        /// 优惠金额,格式：xxxx.xx 无优惠时返回0.00
        /// </summary>
        [HttpParam("discountAmount")]
        public string discountAmount { get; set; }

        /// <summary>
        /// 订单状态,0:已结帐
        ///  1:已撤销
        ///  2:部分结帐
        ///  4:未结帐
        ///  7:冻结交易-冻结金额已经全部结账
        ///  8:冻结交易，冻结金额只结帐了一部分
        /// </summary>
        [HttpParam("orderStatus")]
        public string orderStatus { get; set; }

        /// <summary>
        /// 	银行处理日期,格式：yyyyMMdd
        /// </summary>
        [HttpParam("settleDate")]
        public string settleDate { get; set; }

        /// <summary>
        /// 银行处理时间,格式：HHmmss
        /// </summary>
        [HttpParam("settleTime")]
        public string settleTime { get; set; }

        /// <summary>
        /// 卡类型,02：本行借记卡；
        ///     03：本行贷记卡；
        ///     08：他行借记卡；
        ///     09：他行贷记卡
        /// </summary>
        [HttpParam("cardType")]
        public string cardType { get; set; }

        /// <summary>
        /// 商户自定义参数,商户在支付接口中传送的merchantPara参数，超过100字节自动截断。
        /// </summary>
        [HttpParam("merchantPara")]
        public string merchantPara { get; set; }
    }
}
