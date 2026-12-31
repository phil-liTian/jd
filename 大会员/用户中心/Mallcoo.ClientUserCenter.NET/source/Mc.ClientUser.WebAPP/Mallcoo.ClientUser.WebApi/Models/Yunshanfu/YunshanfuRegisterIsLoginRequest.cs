using Mc.ClientUser.API.ContractModel.RiskCenter.Model;
using Mc.Mall.Enum;
using RequestModel = Raven.Rpc.IContractModel.RequestModel;

namespace Mc.ClientUser.API.HostCore.Models.Yunshanfu
{
    public class YunshanfuRegisterIsLoginRequest : RequestModel
    {
        /// <summary>
        /// 参数校验（1、云闪付加密手机号 - AuthCode，2、手机号+验证码）
        /// </summary>
        /// <returns></returns>
        public bool IsValid()
        {
            if (LoginType == LoginType.VCode)
            {
                return AppID.IsTruthy()
                       && MallID.IsTruthy()
                       && OpenID.IsTruthy()
                       && SignID.IsTruthy()
                       && Mobile.IsTruthy()
                       && VCode.IsTruthy();
            }

            return AppID.IsTruthy()
                   && MallID.IsTruthy()
                   && AuthCode.IsTruthy();
        }

        public bool IsValidLoginType()
        {
            return LoginType == LoginType.Other || LoginType == LoginType.VCode;
        }

        /// <summary>
        /// 云闪付小程序AppID
        /// </summary>
        public string AppID { get; set; }

        /// <summary>
        /// 猫酷商场ID
        /// </summary>
        public long MallID { get; set; }
        
        /// <summary>
        /// 云闪付用户ID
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
        /// 云闪付用户授权AuthCode
        /// </summary>
        public string AuthCode { get; set; }
        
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
        /// 是否接入风控中心
        /// </summary>
        public bool UseRiskControl { get; set; } = false;

        /// <summary>
        /// 风控复核参数
        /// </summary>
        public RiskVerifyDto RiskVerifyDto { get; set; }


        /// <summary>
        /// 用户IP
        /// </summary>
        public string IP { get; set; }

    }
}