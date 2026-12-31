using Mc.ClientUser.Enum;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.ClientUser.API.ContractModel
{
    public class CheckSMSCodeCModel
    {
        /// <summary>
        /// 是否已存在手机号
        /// </summary>
        public bool IsMobileHas { get; set; }
        /// <summary>
        /// 手机号是否已绑定过微信
        /// </summary>
        public bool IsBindISV { get; set; }
        /// <summary>
        /// 是否选卡
        /// </summary>
        public bool IsChooseCard { get; set; }
        /// <summary>
        /// 是否注册即开卡
        /// </summary>
        public bool IsRegisterAndOpenCard { get; set; }
        /// <summary>
        /// 验证码是否发送成功
        /// </summary>
        public bool IsCodeSuccess { get; set; }
        /// <summary>
        /// 是否有绑卡字段
        /// </summary>
        public bool HaveBindCardFieldsList { get; set; }
    }


    #region VerSMSCode
    public class CheckSMSCodeRequest : RequestModel
    {
        public long MallID { get; set; }
        public string Mobile { get; set; }
        public string VCode { get; set; }
        public SMSType SMSType { get; set; }
        #region 微信用户使用
        /// <summary>
        /// OauthID(OpenID)
        /// </summary>
        public string OauthID { get; set; }
        #endregion
    }

    public class CheckSMSCodeResponse : ResponseModel<CheckSMSCodeCModel>
    {

    }
    #endregion
}
