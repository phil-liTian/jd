using Mc.ClientUser.Enum;
using Mc.Mall.Enum;
using Raven.Rpc.IContractModel;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.Serialization;
using System.Text;
using System.Threading.Tasks;

namespace Mc.ClientUser.Service.ContractModel
{
    public class SMSVCodeCModel
    {
        /// <summary>
        /// 商场id
        /// </summary>
        public long MallID { get; set; }

        /// <summary>
        /// 手机号码
        /// </summary>
        public string Mobile { get; set; }

        /// <summary>
        /// 验证码
        /// </summary>
        public string VCode { get; set; }
    }

    #region VerSMSCode
    /// <summary>
    /// VerSMSCode
    /// </summary>
    public class VerSMSCodeRequest : RequestModel,ISearchKey
    {
        public long MallID{get;set;}
        public string Mobile{get;set;}
        public string VCode{get;set;}
        public SMSType SMSType{ get; set;}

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
        #endregion

        public string GetSearchKey()
        {
            return string.Format("mid:{0},mobile:{1}", MallID.ToString(), Mobile);
        }
    }

    /// <summary>
    /// VerSMSCodeResponse
    /// </summary>
    public class VerSMSCodeResponse : ResponseModel<int>
    {

    }
    #endregion

    #region SendSMSCode
    public class SendSMSCodeRequest : RequestModel,ISearchKey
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

        #endregion

        public string GetSearchKey()
        {
            return string.Format("mid:{0},mobile:{1}", MallID.ToString(), Mobile);
        }
    }

    public class SendSMSCodeResponse : ResponseModel<int>
    {

    }
    #endregion

}
