using Mc.PayCenter.Enum;
using Raven.Rpc.IContractModel;

namespace Mc.PayCenter.Protocol
{
    /// <summary>
    /// 查询用户积分提交状态请求参数
    /// </summary>
    public class QueryUserPointCommitStatusRequest : RequestModel, ISearchKey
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
        /// 页面类型
        /// </summary>
        public BonusRemindPageType? PageType { get; set; }
        

        /// <summary>
        /// key值
        /// </summary>
        /// <returns></returns>

        public string GetSearchKey()
        {
            return ChannelUserId;
        }
    }
}
