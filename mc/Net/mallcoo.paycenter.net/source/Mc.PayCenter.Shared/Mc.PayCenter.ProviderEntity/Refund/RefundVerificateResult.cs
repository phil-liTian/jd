using Mc.PayCenter.Enum;

namespace Mc.PayCenter.ProviderEntity
{
    /// <summary>
    /// 退款校验结果
    /// </summary>
    public class RefundVerificateResult
    {
        /// <summary>
        /// 是否可以退款
        /// </summary>
        public bool CanRefund { get; set; }

        /// <summary>
        /// 返回代码
        /// </summary>
        public ResponseCode Code { get; set; }
    }
}
