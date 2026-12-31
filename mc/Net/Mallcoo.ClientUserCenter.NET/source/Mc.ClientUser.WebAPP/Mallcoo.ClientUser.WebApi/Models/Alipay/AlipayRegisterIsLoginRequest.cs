using Mc.ClientUser.API.ContractModel.RiskCenter.Model;
using Mc.ClientUser.Enum;
using Mc.ClientUser.Service.ContractModel;
using Mc.Mall.Enum;
using Mc.OPService.ContractModel.Ali;
using RequestModel = Raven.Rpc.IContractModel.RequestModel;

namespace Mc.ClientUser.API.HostCore.Models.Alipay
{
    public class AlipayRegisterIsLoginRequest : RequestModel
    {
        /// <summary>
        /// 参数校验（1、支付宝加密手机号，2、手机号+验证码）
        /// </summary>
        /// <returns></returns>
        public bool IsValid()
        {
            return AppID.IsTruthy()
                   && MallID.IsTruthy()
                   && OpenID.IsTruthy()
                   && SignID.IsTruthy()
                   && Mobile.IsTruthy()
                   && ((LoginType == LoginType.VCode && VCode.IsTruthy()) || LoginType == LoginType.Other);
        }

        public bool IsValidLoginType()
        {
            return LoginType == LoginType.Other || LoginType == LoginType.VCode;
        }

        /// <summary>
        /// 转换为短信验证Model
        /// </summary>
        /// <returns></returns>
        public VerSMSCodeRequest ToVerSMSCodeRequest() => new VerSMSCodeRequest
        {
            MallID = MallID,
            Mobile = Mobile,
            SMSType = SMSType.Register,
            VCode = VCode
        };

        /// <summary>
        /// 转换为支付宝解密Model
        /// </summary>
        /// <returns></returns>
        public AliAesDencryptRequest ToAliAesDencryptRequest() => new AliAesDencryptRequest
        {
            AppId = AppID,
            MallID = MallID,
            PlatForm = OPService.Enum.PlatForm.Ali,
            BizContent = Mobile
        };
        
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
        /// 猫酷轻用户ID
        /// </summary>
        public string LightUID { get; set; }
        
        /// <summary>
        /// OpenID加密字符串
        /// </summary>
        public string SignID { get; set; }
        
        /// <summary>
        /// 手机号
        /// </summary>
        public string Mobile { get; set; }
        
        /// <summary>
        /// 验证码
        /// </summary>
        public string VCode { get; set; }
        
        /// <summary>
        /// 登录方式（验证码登录/支付宝加密手机号登录）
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

    }
}