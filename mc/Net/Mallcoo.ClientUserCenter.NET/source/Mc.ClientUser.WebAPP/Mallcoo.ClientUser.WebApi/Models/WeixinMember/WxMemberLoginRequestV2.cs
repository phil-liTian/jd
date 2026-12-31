
using Mc.ClientUser.API.ContractModel.RiskCenter.Model;
using Mc.Mall.Enum;
using Raven.Rpc.IContractModel;

namespace Mc.ClientUser.API.HostCore.Models.Alipay
{
    public class WxMemberLoginRequestV2 : RequestModel
    {
        public bool IsInvalid() => !IsValid();
        public bool IsValid()
        {
            return MallID > 0 && (!string.IsNullOrWhiteSpace(AuthCode) || !string.IsNullOrWhiteSpace(MiniAuthCode) || !string.IsNullOrWhiteSpace(MiniAppID));
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="miniAppId"></param>
        /// <returns></returns>
        public WxMemberLoginRequestV2 WithMiniAppID(string miniAppId)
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
        /// 微信公众号OpenId授权码
        /// </summary>
        public string AuthCode { get; set; }

        /// <summary>
        /// 小程序OpenId授权码
        /// </summary>
        public string MiniAuthCode { get; set; }
        /// <summary>
        /// 小程序OpenID
        /// </summary>
        public string MiniAppID { get; set; }
        /// <summary>
        /// 猫酷轻用户ID
        /// </summary>
        public string LightUID { get; set; }

        #region 图形验证码
        /// <summary>
        /// 图形验 Keyword
        /// </summary>
        public string Keyword { get; set; }

        /// <summary>
        /// 登录、注册、完善手机等
        /// </summary>
        public MobileType Scene { get; set; }

        /// <summary>
        /// 类型，短信：1,图形：2
        /// </summary>
        public int GraphicType { get; set; }

        /// <summary>
        /// 图形验证码
        /// </summary>
        public string GraphicVCode { get; set; }

        /// <summary>
        /// 京东滑块验证码验证所需参数
        /// </summary>
        public ContractModel.VerifySlideTokenCRequest VerifySlideTokenCRequest { get; set; }

        #endregion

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