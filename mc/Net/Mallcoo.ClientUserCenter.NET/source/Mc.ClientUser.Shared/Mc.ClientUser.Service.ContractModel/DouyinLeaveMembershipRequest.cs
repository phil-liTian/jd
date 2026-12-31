

namespace Mc.ClientUser.Service.ContractModel
{

    /// <summary>
    /// 抖音退会通知
    /// </summary>
    public class DouyinLeaveMembershipRequest
    {
        /// <summary>
        /// 抖音用户的唯一标记id；
        /// </summary>
        public string OpenId { get; set; }

        /// <summary>
        /// 商家抖音来客品牌户 id，类似于集团ID
        /// </summary>
        public string AccountId { get; set; }

        /// <summary>
        /// 用户绑定手机号
        /// </summary>
        public string Mobile { get; set; }

    }
}
