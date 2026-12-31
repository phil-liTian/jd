using System.ComponentModel;

namespace Mc.PayCenter.Enum.CustomDeclare
{
    /// <summary>
    /// 核验机构，银联-UNIONPAY，网联-NETSUNION，其他-OTHERS(如余额支付，零钱通支付等)
    /// </summary>
    public enum VerifyDepartmentType
    {
        /// <summary>
        /// 无意义
        /// </summary>
        [Description("无意义")]
        None = 0,

        /// <summary>
        /// 银联
        /// </summary>
        [Description("银联")]
        UNIONPAY = 1,

        /// <summary>
        /// 网联
        /// </summary>
        [Description("网联")]
        NETSUNION = 2,

        /// <summary>
        /// 其他
        /// </summary>
        [Description("其他")]
        OTHERS = 3,
    }
}
