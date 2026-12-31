using System.Collections.Generic;

namespace Mc.PayCenter.SDK.WxPayNew.WxResult.CustomDeclare
{
    /// <summary>
    /// 报关查询应答参数
    /// </summary>
    public class WxPayNewCustomDeclareQueryResult : WxV2Result
    {
        /// <summary>
        /// 微信支付订单号
        /// </summary>
        public string transaction_id { get; set; }

        /// <summary>
        /// 笔数
        /// </summary>
        public int count { get; set; }

        /// <summary>
        /// 
        /// </summary>
        public List<WxPayNewCustomDeclarSubOrder> CustomDeclarSubOrders { get; set; }

    }

    /// <summary>
    /// 报关子单实体类
    /// </summary>
    public class WxPayNewCustomDeclarSubOrder
    {

        /// <summary>
        ///商户子订单号
        /// </summary>
        public string sub_order_no { get; set; }

        /// <summary>
        ///微信子订单号
        /// </summary>
        public string sub_order_id { get; set; }

        /// <summary>
        ///商户海关备案号
        /// </summary>
        public string mch_customs_no { get; set; }


        /// <summary>
        /// 海关
        /// </summary>
        public string customs { get; set; }

        /// <summary>
        /// 关税
        /// </summary>
        public int duty { get; set; }


        /// <summary>
        /// 币种
        /// </summary>
        public string fee_type { get; set; }
        /// <summary>
        /// 应付金额
        /// </summary>
        public int order_fee { get; set; }
        /// <summary>
        ///物流费
        /// </summary>
        public int transport_fee { get; set; }

        /// <summary>
        /// 商品价格
        /// </summary>
        public int product_fee { get; set; }

        /// <summary>
        /// 状态码
        /// UNDECLARED -- 未申报
        /// SUBMITTED -- 申报已提交（订单已经送海关，商户重新申报，并且海关还有修改接口，那么记录的状态会是这个）
        /// PROCESSING -- 申报中
        /// SUCCESS -- 申报成功
        /// AIL -- 申报失败
        /// EXCEPT --海关接口异常
        /// </summary>
        public string state { get; set; }

        /// <summary>
        /// 申报结果说明，如果状态是失败或异常，显示失败原因
        /// </summary>
        public string explanation { get; set; }


        /// <summary>
        /// 最后更新时间
        /// </summary>
        public string modify_time { get; set; }

        /// <summary>
        /// 订购人和支付人身份信息校验结果
        /// UNCHECKED 商户未上传订购人身份信息
        /// SAME 商户上传的订购人身份信息与支付人身份信息一致
        /// DIFFERENT 商户上传的订购人身份信息与支付人身份信息不一致
        /// </summary>
        /// 

        public string cert_check_result { get; set; }

        /// <summary>
        ///验核机构,验核机构包括：银联-UNIONPAY,网联-NETSUNION其他-OTHERS(如余额支付，零钱通支付等)
        ///注：商户需将该字段取值UNIONPAY, NETSUNION, OTHERS映射至海关verDept字段的1、2、3
        /// </summary>
        public string verify_department { get; set; }

        /// <summary>
        /// 验核机构交易流水号
        /// </summary>
        public string verify_department_trade_id { get; set; }
    }


}
