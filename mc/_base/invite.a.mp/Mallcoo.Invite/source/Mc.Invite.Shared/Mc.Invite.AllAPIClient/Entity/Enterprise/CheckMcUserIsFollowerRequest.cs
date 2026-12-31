

using Raven.Rpc.IContractModel;

namespace Mc.Invite.AllAPIClient.Entity
{
    /// <summary>
    /// 企微查询商场开通权限请求参数
    /// </summary>
    public class CheckMcUserIsFollowerRequest: GetBusinessConfigRequest
    {
       
        public long mcUserId { get; set; }
    }


    /// <summary>
    /// 企微查询商场开通权限请求参数
    /// </summary>
    public class GetBusinessConfigRequest: RequestModel
    {
        /// <summary>
        /// 配置id
        /// </summary>
        public long businessConfigId { get; set; }

    }
}
