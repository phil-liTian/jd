

using System.Collections.Generic;

namespace Mc.ClientUser.Service.ContractModel
{

    /// <summary>
    /// 抖音授权通知
    /// </summary>
    public class DouyinAuthRequest
    {
        /// <summary>
        /// 授权信息
        /// </summary>
        public DouyinAppAuthDto AuthInfo { get; set; }

        /// <summary>
        /// 授权对象ID（会员池ID或商场ID）
        /// </summary>
        public string NewAuthObjectId { get; set; }

        /// <summary>
        /// 授权对象类型：member_pool|会员池，mall|商场
        /// </summary>
        public string NewAuthObjectType { get; set; }

        /// <summary>
        /// 是否授权成功
        /// </summary>
        public bool AuthSuccess { get; set; }

        /// <summary>
        /// 消息（成功或失败原因）
        /// </summary>
        public string Message { get; set; }

    }

    public class DouyinAppAuthDto {

        /// <summary>
        /// 抖音来客品牌ID
        /// </summary>
        public string AccountId { get; set; }

        /// <summary>
        /// 解决方案key列表
        /// </summary>
        public List<string> SolutionKeys { get; set; }

        /// <summary>
        /// 授权对象ID（会员池ID或商场ID）
        /// </summary>
        public string AuthObjectId { get; set; }

        /// <summary>
        /// 授权对象类型：member_pool|会员池，mall|商场
        /// </summary>
        public string AuthObjectType { get; set; }
    }
}
