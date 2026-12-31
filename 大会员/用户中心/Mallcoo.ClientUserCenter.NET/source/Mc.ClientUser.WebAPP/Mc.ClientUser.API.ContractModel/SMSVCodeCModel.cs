using Mc.ClientUser.Enum;
using Mc.Mall.Enum;
using Raven.Rpc.IContractModel;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.ClientUser.API.ContractModel
{
    public class SendSMSCodeRequest : RequestModel, ISearchKey
    {
        public long MallID
        {
            get;
            set;
        }
        public string Mobile
        {
            get;
            set;
        }
        public SMSType SMSType
        {
            get; set;
        }

        #region 第三方平台用户ID
        /// <summary>
        /// OauthID(OpenID)
        /// </summary>
        public string OauthID { get; set; }
        /// <summary>
        /// 平台类型
        /// </summary>
        public SNSType SNSType { get; set; }
        #endregion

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
        public VerifySlideTokenCRequest VerifySlideTokenCRequest { get; set; }

        #endregion

        public string GetSearchKey()
        {
            return string.Format("mid:{0},mobile:{1}", MallID.ToString(), Mobile);
        }
    }

    public class SendSMSCode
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
        /// 验证码是否发送成功
        /// </summary>
        public bool IsSendCode { get; set; }
    }

    public class SendSMSCodeResponse : ResponseModel<SendSMSCode>
    {

    }
}
