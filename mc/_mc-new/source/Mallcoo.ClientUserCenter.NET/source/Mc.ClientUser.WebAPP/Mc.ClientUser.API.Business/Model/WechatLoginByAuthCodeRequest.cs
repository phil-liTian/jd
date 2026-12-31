using Mc.ClientUser.Service.ContractModel;

namespace Mc.ClientUser.API.Business.Model
{
    public class WechatLoginByAuthCodeRequest : RequestModel
    {
        public bool IsValid() => MallID > 0 && !string.IsNullOrWhiteSpace(AuthCode);
        
        /// <summary>
        /// 猫酷商场ID
        /// </summary>
        public long MallID { get; set; }

        /// <summary>
        /// 授权码
        /// </summary>
        public string AuthCode { get; set; }
        
        /// <summary>
        /// 微信应用ID
        /// </summary>
        public string AppID { get; set; }
        /// <summary>
        /// 猫酷轻用户ID
        /// </summary>
        public string LightUID { get; set; }
    }
}