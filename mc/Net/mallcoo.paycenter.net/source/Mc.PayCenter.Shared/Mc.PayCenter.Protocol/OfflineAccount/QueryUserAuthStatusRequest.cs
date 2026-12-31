using Mc.PayCenter.Enum;
using Raven.Rpc.IContractModel;

namespace Mc.PayCenter.Protocol
{

    /// <summary>
    /// 查询用户授权状态请求参数
    /// </summary>
    public class QueryUserAuthStatusRequest : RequestModel, ISearchKey
    {
        /// <summary>
        /// 商场ID
        /// </summary>
        public long MallID { get; set; }

        /// <summary>
        /// appId
        /// </summary>
        public string AppId { get; set; }

        /// <summary>
        /// 支付发起者在公众号下openid
        /// </summary>
        public string ChannelUserId { get; set; }

        /// <summary>
        /// 用户ID
        /// </summary>
        public long UserId { get; set; }

        /// <summary>
        /// 线下支付渠道
        /// </summary>
        public OffLinePayChannel OffLinePayChannel { get; set; }

        /// <summary>
        /// tracing查询字段
        /// </summary>
        /// <returns></returns>
        public string GetSearchKey()
        {
            return ChannelUserId;
        }
    }
}
