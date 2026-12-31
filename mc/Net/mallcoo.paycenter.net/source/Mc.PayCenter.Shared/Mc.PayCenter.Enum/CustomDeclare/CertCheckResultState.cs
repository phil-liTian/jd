using System.ComponentModel;

namespace Mc.PayCenter.Enum
{
    /// <summary>
    /// 身份校验状态
    /// </summary>
    public enum CertCheckResultState
    {
        /// <summary>
        /// 无意义
        /// </summary>
        [Description("None")]
        None = 0,

        [Description("商户未上传订购人身份信息")]
        UNCHECKED = 1,

        [Description("商户上传的订购人身份信息与支付人身份信息一致")]
        SAME = 2,

        [Description("商户上传的订购人身份信息与支付人身份信息不一致")]
        DIFFERENT = 3
    }
}
