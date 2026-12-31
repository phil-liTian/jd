using Mc.ClientUser.Enum;
using Mc.Mall.Enum;
using Raven.Rpc.IContractModel;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace Mallcoo.LiteApp.ClientApp.WebSite.Models
{
    public class UserRegisterAndLoginCModel
    {
        /// <summary>
        /// MallID
        /// </summary>
        public long MallID { get; set; }
        /// <summary>
        /// 手机号
        /// </summary>
        public string Mobile { get; set; }
        /// <summary>
        /// 项目类型
        /// </summary>
        public long ProjectType { get; set; }
        /// <summary>
        /// 登陆Token
        /// </summary>
        public string Token { get; set; }
        /// <summary>
        /// 用户ID
        /// </summary>
        public long UID { get; set; }
        /// <summary>
        /// 昵称
        /// </summary>
        public string NickName { get; set; }
        /// <summary>
        /// 头像
        /// </summary>
        public string Avatar { get; set; }

        /// <summary>
        /// 是否是注册
        /// </summary>
        public bool IsRegister { get; set; }
        /// <summary>
        ///  20,  //取黑名单接口返回interceptCode  0 表示不拦截 10 用户冻结 20 黑名单 30 号段(禁止) 31号段(需小程序组件登录)
        /// </summary>
        public int InterceptCode { get; set; }
        /// <summary>
        /// 取黑名单接口返回serviceMobile
        /// </summary>
        public string ServiceMobile { get; set; }
    }


    public class UserRegisterAndLoginRequest : RequestModel, ISearchKey
    {
        /// <summary>
        /// 商场ID
        /// </summary>
        public long MallID { get; set; }
        /// <summary>
        /// UserID
        /// </summary>
        public long UserID { get; set; }
        /// <summary>
        /// 国际手机号区号
        /// </summary>
        public string InternationalMobileCode { get; set; }
        /// <summary>
        /// 手机号码
        /// </summary>
        public string Mobile { get; set; }
        /// <summary>
        /// 当前手机号
        /// </summary>
        public string CurMobile { get; set; }
        /// <summary>
        /// WeChatOpenID
        /// </summary>
        public string WeChatOpenID { get; set; }
        /// <summary>
        /// 轻UID
        /// </summary>
        public string LightUID { get; set; }
        /// <summary>
        /// WeChatMiniProgramOpenID
        /// </summary>
        public string WeChatMiniProgramOpenID { get; set; }
        /// <summary>
        /// WeChatMiniProgramUnionID
        /// </summary>
        public string WeChatMiniProgramUnionID { get; set; }
        /// <summary>
        /// 微信小程序APPID
        /// </summary>
        public string AppID { get; set; }
        /// <summary>
        /// Code
        /// </summary>
        public string Code { get; set; }
        /// <summary>
        /// EncryptedData
        /// </summary>
        public string EncryptedData { get; set; }
        /// <summary>
        /// Iv
        /// </summary>
        public string Iv { get; set; }
        /// <summary>
        /// 第三方平台类型
        /// </summary>
        public Mc.Mall.Enum.SNSType SNSType { get; set; }
        /// <summary>
        /// 短信验证码类型
        /// </summary>
        public SMSType SMSType { get; set; }
        /// <summary>
        /// 短信验证码
        /// </summary>
        public string VCode { get; set; }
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

        #region 业务来源
        /// <summary>
        /// 业务来源ID{开放平台：1}
        /// </summary>
        public int BusinessSourceID { get; set; }
        /// <summary>
        /// 业务来源自定义数据
        /// </summary>
        public string BusinessSourceData { get; set; }
        #endregion

        public string GetSearchKey()
        {
            return string.Format("mid:{0},mobile:{1},wxopenid:{2},wxminiopenid:{3}", MallID.ToString(), Mobile, WeChatOpenID, WeChatMiniProgramOpenID);
        }
    }

    public class UserRegisterAndLoginResponse : ResponseModel<UserRegisterAndLoginCModel>
    {

    }
}