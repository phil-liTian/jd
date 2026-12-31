using Raven.Rpc.IContractModel;

namespace Mc.ClientUser.API.HostCore.Models
{
    /// <summary>
    /// 用户自动积分授权成功请求参数
    /// </summary>
    public class AutoIntegralAuthRequest : RequestModel
    {
        /// <summary>
        /// 参数校验失败
        /// </summary>
        /// <returns></returns>
        public bool IsInvalid() => !IsValid();

        /// <summary>
        /// 参数校验成功
        /// </summary>
        /// <returns></returns>
        private bool IsValid()
        {
            return MallID > 0 && UID > 0 && !string.IsNullOrWhiteSpace(AppID) && !string.IsNullOrWhiteSpace(OpenID);
        }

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
        /// 云闪付用户授权AuthCode
        /// </summary>
        public string AuthCode { get; set; }

        /// <summary>
        /// 支付宝自动积分授权Scope
        /// </summary>
        public string Scope { get; set; }
        
        /// <summary>
        /// OpenID加密字符串
        /// </summary>
        public string SignID { get; set; }
    }
}