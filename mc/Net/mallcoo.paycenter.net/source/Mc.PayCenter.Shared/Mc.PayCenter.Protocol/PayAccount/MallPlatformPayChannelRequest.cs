using Raven.Rpc.IContractModel;

namespace Mc.PayCenter.Protocol.PayAccount
{

    /// <summary>
    /// 获取商场平台支付渠道请求参数
    /// </summary>
    public class MallPlatformPayChannelRequest : RequestModel, ISearchKey, IRequestValidate
    {
        /// <summary>
        /// 商场ID
        /// </summary>
        public long MallId { get; set; }

        /// <summary>
        /// 验证基础字段的情况
        /// </summary>
        /// <returns></returns>
        public bool Validate()
        {
            if (MallId <= 0 )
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
