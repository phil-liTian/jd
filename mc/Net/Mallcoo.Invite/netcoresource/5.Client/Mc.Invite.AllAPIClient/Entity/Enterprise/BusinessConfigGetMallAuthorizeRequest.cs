using Raven.Rpc.IContractModel;

namespace Mc.Invite.AllAPIClient.Entity
{
    /// <summary>
    /// 企微查询商场开通权限请求参数
    /// </summary>
    public class BusinessConfigGetMallAuthorizeRequest : RequestModel
    {
        /// <summary>
        /// 记录更新者id
        /// </summary>
        public long mallId { get; set; }
    }
}
