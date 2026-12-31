using Mallcoo.Extensions;
using Mc.ClientUser.API.ContractModel.RiskCenter.Model;
using Mc.Mall.Enum;
using Raven.Rpc.IContractModel;

namespace Mc.ClientUser.API.Business.Model
{
    public class WechatRegisterIsLoginRequest : RequestModel
    {
        /// <summary>
        /// 参数校验（1、手机号+验证码+微信AuthCode）
        /// </summary>
        /// <returns></returns>
        public bool IsValid()
        {
            return IsValidLoginType() && MallID.IsTruthy()
                                      && (AuthCode.IsTruthy() || OpenID.IsTruthy())
                                      && Mobile.IsTruthy()
                                      && VCode.IsTruthy();
        }

        public bool IsValidLoginType()
        {
            return LoginType == LoginType.VCode;
        }

        /// <summary>
        /// 微信AppID
        /// </summary>
        public string AppID { get; set; }

        /// <summary>
        /// 猫酷商场ID
        /// </summary>
        public long MallID { get; set; }

        /// <summary>
        /// 微信用户授权AuthCode
        /// </summary>
        public string AuthCode { get; set; }

        /// <summary>
        /// 微信公众号用户ID
        /// </summary>
        public string OpenID { get; set; }

        /// <summary>
        /// OpenID加密字符串
        /// </summary>
        public string SignID { get; set; }

        /// <summary>
        /// 猫酷轻用户ID
        /// </summary>
        public string LightUID { get; set; }

        /// <summary>
        /// 手机号
        /// </summary>
        public string Mobile { get; set; }

        /// <summary>
        /// 验证码
        /// </summary>
        public string VCode { get; set; }

        /// <summary>
        /// 登录方式（验证码登录/云闪付加密手机号登录）
        /// </summary>
        public LoginType LoginType { get; set; }

        /// <summary>
        /// 数据来源
        /// </summary>
        public DataSource DataSource { get; set; }

        /// <summary>
        /// 业务来源ID{开放平台：1}
        /// </summary>
        public int BusinessSourceID { get; set; }

        /// <summary>
        /// 业务来源自定义数据
        /// </summary>
        public string BusinessSourceData { get; set; }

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