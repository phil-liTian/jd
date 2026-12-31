using Raven.Rpc.IContractModel;

namespace Mc.ClientUser.API.HostCore.Models.Alipay
{
    public class AlipayAccessTokenRequest : RequestModel
    {
        /// <summary>
        /// 支付宝小程序AppID
        /// </summary>
        public string AppID { get; set; }

        /// <summary>
        /// 猫酷商场ID
        /// </summary>
        public long MallID { get; set; }

        /// <summary>
        /// 支付宝用户ID
        /// </summary>
        public string OpenID { get; set; }
        
        /// <summary>
        /// 猫酷用户ID
        /// </summary>
        public long UID { get; set; }
        
        /// <summary>
        /// 支付宝授权Token
        /// </summary>
        public string AccessToken { get; set; }
    }
}