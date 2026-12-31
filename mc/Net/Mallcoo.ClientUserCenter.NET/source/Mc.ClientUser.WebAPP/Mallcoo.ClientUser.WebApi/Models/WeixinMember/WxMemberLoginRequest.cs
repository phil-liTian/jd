using Mc.ClientUser.API.ContractModel.RiskCenter.Model;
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

        #region 风控中心参数

        /// <summary>
        /// 是否启用风控检查（Controller 层设置）
        /// </summary>
        public bool UseRiskControl { get; set; } = false;

        /// <summary>
        /// 风控核验相关参数（当风控处置为需要核验时，需要传入）
        /// </summary>
        public RiskVerifyDto RiskVerifyDto { get; set; }

        /// <summary>
        /// 用户IP
        /// </summary>
        public string IP { get; set; }

        #endregion
    }
}