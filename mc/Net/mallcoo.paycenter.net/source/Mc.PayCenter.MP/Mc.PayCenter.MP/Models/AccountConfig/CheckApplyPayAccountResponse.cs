using Mc.PayCenter.Enum;

namespace Mc.PayCenter.MP.Models
{
    /// <summary>
    /// 验证申请商户支付账号返回
    /// </summary>
    public class CheckApplyPayAccountResponse : ResponseModelOld<List<CheckApplyPayAccountModel>>
    {

    }

    public class CheckApplyPayAccountModel
    {
        /// <summary>
        /// 进件渠道
        /// </summary>
        public ApplyChannelType ApplyChannel { get; set; }
        /// <summary>
        /// 是否可以申请进件
        /// </summary>
        public bool IsCanApply { get; set; }

        /// <summary>
        /// 错误原因
        /// </summary>
        public string ErrMsg { get; set; }
    }
}