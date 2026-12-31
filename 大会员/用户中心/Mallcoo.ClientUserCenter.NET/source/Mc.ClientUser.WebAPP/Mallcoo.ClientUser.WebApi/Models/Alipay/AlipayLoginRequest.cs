using Mc.ClientUser.API.ContractModel.RiskCenter.Model;
using Raven.Rpc.IContractModel;

namespace Mc.ClientUser.API.HostCore.Models.Alipay
{
    public class AlipayLoginRequest : RequestModel
    {
        public bool IsInvalid() => !IsValid();
        public bool IsValid()
        {
            return MallID > 0 && (!string.IsNullOrWhiteSpace(AuthCode) || !string.IsNullOrWhiteSpace(OpenID));
        }
        
        /// <summary>
        /// 验签成功校验
        /// </summary>
        /// <returns></returns>
        public bool IsValidSign()
        {
            if (!string.IsNullOrWhiteSpace(AuthCode))
            {
                return true;
            }
            return !string.IsNullOrWhiteSpace(OpenID)
                   && !string.IsNullOrWhiteSpace(SignID)
                   && AesOpenIdUtil.FromEncrypt(SignID).DecryptID == OpenID;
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
        /// 支付宝授权Auth Code
        /// </summary>
        public string AuthCode { get; set; }
        
        /// <summary>
        /// 支付宝用户ID
        /// </summary>
        public string OpenID { get; set; }

        /// <summary>
        /// 猫酷轻用户ID
        /// </summary>
        public string LightUID { get; set; }
        
        /// <summary>
        /// OpenID加密字符串
        /// </summary>
        public string SignID { get; set; }

        /// <summary>
        /// 是否接入风控中心
        /// </summary>
        public bool UseRiskControl { get; set; } = false;

        /// <summary>
        /// 风控核验参数
        /// </summary>
        public RiskVerifyDto RiskVerifyDto { get; set; }

        /// <summary>
        /// IP地址
        /// </summary>
        public string IP { get; set; }

        /// <summary>
        /// 登录方式
        /// </summary>
        public int LoginType = 2;//1|静默登录 2|快捷登录 3|短信验证码登陆后的领卡动作
    }
}