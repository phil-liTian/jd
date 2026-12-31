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

    public class UserLoginCModel
    {
        /// <summary>
        /// 用户ID
        /// </summary>
        public long UID { get; set; }

        /// <summary>
        /// MallID
        /// </summary>
        public long MallID { get; set; }

        /// <summary>
        /// 登陆Token
        /// </summary>
        public string Token { get; set; }

        /// <summary>
        ///项目类型
        /// </summary>
        public long ProjectType { get; set; }

        /// <summary>
        /// 手机号
        /// </summary>
        public string Mobile
        {
            get
            {
                if (!string.IsNullOrWhiteSpace(_Mobile) && _Mobile.StartsWith("Phone"))
                {
                    return "";
                }

                return _Mobile;
            }

            set { _Mobile = value; }
        }
        /// <summary>
        ///手机号
        /// </summary>
        private string _Mobile { get; set; }

    }

    #region APP Login
    public class UserLoginCModelRequest : RequestModel, ISearchKey
    {
        /// <summary>
        /// 商场ID
        /// </summary>
        public long MallID { get; set; }
        /// <summary>
        /// 手机号码
        /// </summary>
        public string Mobile { get; set; }
        /// <summary>
        /// 登陆密码
        /// </summary>
        public string Pwd { get; set; }
        /// <summary>
        /// 登陆验证码
        /// </summary>
        public string VCode { get; set; }
        /// <summary>
        /// 登录方式
        /// </summary>
        public LoginType LoginType { get; set; }
        /// <summary>
        /// OauthID(OpenID)
        /// </summary>
        public string OauthID { get; set; }
        /// <summary>
        /// 第三方平台类型
        /// </summary>
        public SNSType SNSType { get; set; }
        /// <summary>
        ///轻UID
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
        #endregion
        /// <summary>
        /// 用户授权token
        /// </summary>
        public string AuthToken { get; set; }
        /// <summary>
        /// AppID
        /// </summary>
        public string AppID { get; set; }
        /// <summary>
        /// IP地址
        /// </summary>
        public string IP { get; set; }

        public string GetSearchKey()
        {
            return string.Format("mid:{0},mobile:{1}", MallID.ToString(), Mobile);
        }
    }

    [DataContract]
    public class UserLoginCModelResponse : ResponseModel<UserLoginCModel>
    {

    }
    #endregion


    #region WX Login
    public class WXLoginRequest : RequestModel
    {
        /// <summary>
        /// MallID
        /// </summary>
        public long MallID { get; set; }
        /// <summary>
        /// OauthID(OpenID)
        /// </summary>
        public string OauthID { get; set; }
        /// <summary>
        /// 关联用户ID
        /// </summary>
        public long UserID { get; set; }
        /// <summary>
        /// 是否关注
        /// </summary>
        public bool IsSubscribe { get; set; }
        /// <summary>
        ///轻UID
        /// </summary>
        public string LightUID { get; set; }

        /// <summary>
        /// 是否不创建用户（商场配置"微信自动创建用户"无手机号的问题，新版微信H5不再通过LoginWX自动创建用户）
        /// </summary>
        public bool IsNotCreateUser { get; set; }
        /// <summary>
        /// IP地址
        /// </summary>
        public string IP { get; set; }
    }
    #endregion

    #region LoginWXMini
    public class LoginWxMiniRequest : RequestModel
    {
        /// <summary>
        /// 商场ID
        /// </summary>
        public long MallID { get; set; }
        /// <summary>
        /// 手机号码
        /// </summary>
        public string Mobile { get; set; }
        /// <summary>
        /// 登陆验证码
        /// </summary>
        public string VCode { get; set; }
        /// <summary>
        /// 微信openid
        /// </summary>
        public string OpenID { get; set; }
        /// <summary>
        /// 微信小程序openid
        /// </summary>
        public string MiniOpenID { get; set; }
        /// <summary>
        /// 微信UnionID
        /// </summary>
        public string UnionID { get; set; }
        /// <summary>
        /// 验证码类型
        /// </summary>
        public SMSType SMSType { get; set; }
        /// <summary>
        ///轻UID
        /// </summary>
        public string LightUID { get; set; }
        /// <summary>
        ///公众号APPID
        /// </summary>
        public string AppID { get; set; }
        /// <summary>
        ///小程序APPID
        /// </summary>
        public string MiniAppID { get; set; }
        /// <summary>
        ///登录IP
        /// </summary>
        public string IP { get; set; }

    }
    #endregion

    public class LoginAlipayRequest : RequestModel
    {
        /// <summary>
        /// MallID
        /// </summary>
        public long MallID { get; set; }
        /// <summary>
        /// OauthID(OpenID)
        /// </summary>
        public string OauthID { get; set; }
    }

    public class LoginForThirdRequest : RequestModel
    {
        /// <summary>
        /// 商场ID
        /// </summary>
        public long MallID { get; set; }
        /// <summary>
        /// 手机号
        /// </summary>
        public string Mobile { get; set; }
        /// <summary>
        /// 用户ID
        /// </summary>
        public long UserID { get; set; }
        /// <summary>
        /// 第三方平台类型
        /// </summary>
        public SNSType SNSType { get; set; }
        /// <summary>
        /// 第三方平台openid
        /// </summary>
        public string OpenID { get; set; }
        /// <summary>
        ///轻UID
        /// </summary>
        public string LightUID { get; set; }
    }

    #region loginBySnsType
    public class LoginBySnsTypeRequest : RequestModel, ISearchKey
    {
        /// <summary>
        /// 商场ID
        /// </summary>
        public long MallID { get; set; }
        /// <summary>
        /// 手机号码
        /// </summary>
        public string Mobile { get; set; }
        
        /// <summary>
        /// OpenID
        /// </summary>
        public string OpenID { get; set; }
        /// <summary>
        /// 第三方平台类型
        /// </summary>
        public SNSType SNSType { get; set; }

        /// <summary>
        ///轻UID
        /// </summary>
        public string LightUID { get; set; }
        /// <summary>
        /// AppID
        /// </summary>
        public string AppID { get; set; }

        public string GetSearchKey()
        {
            return string.Format("mid:{0},mobile:{1}", MallID.ToString(), Mobile);
        }
    }

    #endregion

}
