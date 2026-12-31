using Raven.Rpc.IContractModel;

namespace Mc.ClientUser.API.HostCore.Models.Alipay
{
    public class WxMemberLoginRequest : RequestModel
    {
        public bool IsInvalid() => !IsValid();
        public bool IsValid()
        {
            return MallID > 0 && (!string.IsNullOrWhiteSpace(OpenID) || !string.IsNullOrWhiteSpace(MiniOpenID));
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="miniAppId"></param>
        /// <returns></returns>
        public WxMemberLoginRequest WithMiniAppID(string miniAppId)
        {
            if (this != null)
            {
                MiniAppID = miniAppId;
            }
            return this;
        }

        /// <summary>
        /// 猫酷商场ID
        /// </summary>
        public long MallID { get; set; }
        /// <summary>
        /// 微信用户ID
        /// </summary>
        public string OpenID { get; set; }
        /// <summary>
        /// 小程序OpenID
        /// </summary>
        public string MiniOpenID { get; set; }
        /// <summary>
        /// 小程序OpenID
        /// </summary>
        public string MiniAppID { get; set; }
        /// <summary>
        /// 猫酷轻用户ID
        /// </summary>
        public string LightUID { get; set; }

        public string AuthCode { get; set; }
    }
}