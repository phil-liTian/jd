using Raven.Rpc.IContractModel;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace Mallcoo.LiteApp.ClientApp.WebSite.Models
{
    public class LoginForThirdCModel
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
        /// 微信小程序openid
        /// </summary>
        public string WeChatMiniProgramOpenID { get; set; }
        /// <summary>
        /// 微信小程序unionID
        /// </summary>
        public string WeChatMiniProgramUnionID { get; set; }
        /// <summary>
        /// 昵称
        /// </summary>
        public string NickName { get; set; }
        /// <summary>
        /// 头像
        /// </summary>
        public string Avatar { get; set; }
    }

    public class LoginForThirdRequest : RequestModel, ISearchKey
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
        /// 小程序unionID
        /// </summary>
        public string MnpUnionID { get; set; }
        /// <summary>
        /// 微信OpenID
        /// </summary>
        public string WxOpenID { get; set; }
        /// <summary>
        /// 轻UID
        /// </summary>
        public string LightUID { get; set; }
        /// <summary>
        /// 小程序appID
        /// </summary>
        public string AppID { get; set; }
        /// <summary>
        /// 根据code获取小程序openid
        /// </summary>
        public string Code { get; set; }
        /// <summary>
        /// UserID
        /// </summary>
        public long UserID { get; set; }
        /// <summary>
        /// 第三方平台类型
        /// </summary>
        public Mc.Mall.Enum.SNSType SNSType { get; set; }
        /// <summary>
        /// 是否不验证 短信验证码 和 图形验证码
        /// </summary>
        public bool NotVCodeAndGraphicVCode { get; set; }
        /// <summary>
        /// 短信验证码
        /// </summary>
        public string VCode { get; set; }
        /// <summary>
        /// 短信验证码类型
        /// </summary>
        public Mc.ClientUser.Enum.SMSType SMSType { get; set; }

        #region 图形验证码
        /// <summary>
        /// 图形验 Keyword
        /// </summary>
        public string Keyword { get; set; }

        /// <summary>
        /// 登录、注册、完善手机等
        /// </summary>
        public Mc.Mall.Enum.MobileType Scene { get; set; }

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
            return string.Format("mid:{0},mobile:{1},openid:{2},userid:{3}", MallID.ToString(), Mobile, OpenID, UserID.ToString());
        }
    }


    public class LoginForThirdCModelResponse : ResponseModel<LoginForThirdCModel>
    {

    }
}