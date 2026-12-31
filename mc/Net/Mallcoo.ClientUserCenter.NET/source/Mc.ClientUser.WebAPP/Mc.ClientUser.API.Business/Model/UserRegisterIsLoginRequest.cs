using Mallcoo.Extensions;
using Mc.ClientUser.API.ContractModel.RiskCenter.Model;
using Mc.ClientUser.Enum;
using Mc.Mall.Enum;
using Raven.Rpc.IContractModel;

namespace Mc.ClientUser.API.Business.Model
{
    public class UserRegisterIsLoginRequest : RequestModel
    {
        /// <summary>
        /// 参数校验
        /// </summary>
        /// <returns></returns>
        public bool IsValid() => LoginType == LoginType.VCode && Mobile.IsTruthy() && VCode.IsTruthy() && MallID.IsTruthy();
        
        /// <summary>
        /// 猫酷商场ID
        /// </summary>
        public long MallID { get; set; }
        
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
        /// 短信验证码类型
        /// </summary>
        public SMSType SMSType { get; set; }

        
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
        /// 风控复核参数
        /// </summary>
        public RiskVerifyDto RiskVerifyDto { get; set; }

        /// <summary>
        /// 用户IP
        /// </summary>
        public string IP { get; set; }
    }
}