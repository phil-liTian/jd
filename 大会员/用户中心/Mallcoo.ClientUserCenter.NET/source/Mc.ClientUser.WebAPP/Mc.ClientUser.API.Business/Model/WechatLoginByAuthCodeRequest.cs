using Mc.ClientUser.API.ContractModel.RiskCenter.Model;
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

        /// <summary>
        /// 是否启用风控中心验证
        /// </summary>
        public bool UseRiskControl { get; set; } = false;

        /// <summary>
        /// 风控验证参数
        /// </summary>
        public RiskVerifyDto RiskVerifyDto { get; set; }

        /// <summary>
        /// 用户IP
        /// </summary>
        public string IP { get; set; }
    }
}