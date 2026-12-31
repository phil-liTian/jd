using Mc.PayCenter.Enum;
using Raven.Rpc.IContractModel;

namespace Mc.PayCenter.Protocol.PayAccount
{
    /// <summary>
    /// 获取平台商场收款账号请求参数
    /// </summary>
    public class PlatformMallPayAccountRequest: RequestModel, ISearchKey, IRequestValidate
    {
        /// <summary>
        /// 商场ID
        /// </summary>
        public long MallId { get; set; }

        /// <summary>
        /// 分账收款账号类型：统一收款账号为1
        /// </summary>
        public int Type { get; set; }

        /// <summary>
        /// 支付渠道（33：电商收付通 ，47：商圈收付通）
        /// </summary>
        public int Channel { get; set; }

        /// <summary>
        /// 验证基础字段的情况
        /// </summary>
        /// <returns></returns>
        public bool Validate()
        {
            if (MallId <= 0 || Type == (int)PaymentAccountType.None)
            {
                return false;
            }
            return true;
        }

        public string GetSearchKey()
        {
            return MallId.ToString();
        }
    }
}
