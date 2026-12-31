using Mc.PayCenter.Enum;
using Mc.PayCenter.Enum.FundOversea;
using System.Collections.Generic;

namespace Mc.PayCenter.SDK.McNotify
{
    /// <summary>
    /// 报关查询结果
    /// </summary>
    public class CustomDeclareQueryResult
    {
        /// <summary>
        /// 结果状态
        /// </summary>
        public CommonResultState Status { get; set; }
        /// <summary>
        /// 错误代码
        /// </summary>
        public string ErrCode { get; set; }
        /// <summary>
        /// 错误信息
        /// </summary>
        public string ErrMsg { get; set; }

        /// <summary>
        /// 报关子单
        /// </summary>
        public List<CustomDeclarSubOrder> CustomDeclarSubOrders { get; set; }

    }

    /// <summary>
    /// 报关子单实体类
    /// </summary>
    public class CustomDeclarSubOrder
    {
        /// <summary>
        ///验核机构,验核机构包括：银联-UNIONPAY,网联-NETSUNION其他-OTHERS(如余额支付，零钱通支付等)
        ///注：商户需将该字段取值UNIONPAY, NETSUNION, OTHERS映射至海关verDept字段的1、2、3
        /// </summary>
        public string VerifyDepartment { get; set; }

        /// <summary>
        /// 验核机构交易流水号
        /// </summary>
        public string VerifyDepartmentTradeId { get; set; }
        /// <summary>
        /// 订购人和支付人身份信息校验结果
        /// </summary>
        /// 
        public CertCheckResultState CertCheckResultState { get; set; }
        /// <summary>
        /// 状态码
        /// </summary>
        public string State { get; set; }

        /// <summary>
        /// 申报结果说明
        /// </summary>
        public string Explanation { get; set; }

        /// <summary>
        /// 最后更新时间
        /// </summary>
        public string ModifyTime { get; set; }
    }
}
