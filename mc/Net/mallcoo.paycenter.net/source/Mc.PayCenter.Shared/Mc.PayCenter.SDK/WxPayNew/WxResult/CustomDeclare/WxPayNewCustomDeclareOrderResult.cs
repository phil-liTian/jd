namespace Mc.PayCenter.SDK.WxPayNew.WxResult.CustomDeclare
{
    /// <summary>
    /// 报关应答参数
    /// </summary>
    public class WxPayNewCustomDeclareOrderResult : WxV2Result
    {
        /// <summary>
        ///商户系统内部订单号，要求32个字符内，只能是数字、大小写字母_-|*@ ，且在同一个商户号下唯一。
        /// </summary>
        [HttpParam("out_trade_no")]
        public string out_order_no { get; set; }

        /// <summary>
        ///商户子订单号
        /// </summary>
        [HttpParam("sub_order_no")]
        public string sub_order_no { get; set; }

        /// <summary>
        ///微信子订单号
        /// </summary>
        [HttpParam("sub_order_id")]
        public string sub_order_id { get; set; }

        /// <summary>
        /// 状态码
        /// UNDECLARED -- 未申报
        /// SUBMITTED -- 申报已提交（订单已经送海关，商户重新申报，并且海关还有修改接口，那么记录的状态会是这个）
        /// PROCESSING -- 申报中
        /// SUCCESS -- 申报成功
        /// AIL -- 申报失败
        /// EXCEPT --海关接口异常
        /// </summary>
        [HttpParam("state")]
        public string state { get; set; }

        /// <summary>
        /// 微信支付订单号
        /// </summary>
        [HttpParam("transaction_id")]
        public string transaction_id { get; set; }

        /// <summary>
        /// 验核机构交易流水号
        /// </summary>
        [HttpParam("verify_department_trade_id")]
        public string verify_department_trade_id { get; set; }
        /// <summary>
        ///验核机构,验核机构包括：银联-UNIONPAY,网联-NETSUNION其他-OTHERS(如余额支付，零钱通支付等)
        ///注：商户需将该字段取值UNIONPAY, NETSUNION, OTHERS映射至海关verDept字段的1、2、3
        /// </summary>
        [HttpParam("verify_department")]
        public string verify_department { get; set; }

        /// <summary>
        /// 订购人和支付人身份信息校验结果
        /// UNCHECKED 商户未上传订购人身份信息
        /// SAME 商户上传的订购人身份信息与支付人身份信息一致
        /// DIFFERENT 商户上传的订购人身份信息与支付人身份信息不一致
        /// </summary>
        /// 
        [HttpParam("cert_check_result")]
        public string cert_check_result { get; set; }

        /// <summary>
        /// 最后更新时间
        /// </summary>
        [HttpParam("modify_time")]
        public string modify_time { get; set; }
    }
}
