using Mc.ClientUser.Enum;
using Mc.Mall.Enum;
using Raven.Rpc.IContractModel;

namespace Mallcoo.LiteApp.ClientApp.WebSite.Models
{
    public class BindMobileCModel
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
        /// 是否绑定成功
        /// </summary>
        public bool IsBindSucess { get; set; }

        /// <summary>
        /// 用户昵称
        /// </summary>
        public string NickName { get; set; }

        /// <summary>
        /// Mobile
        /// </summary>
        public string Mobile { get; set; }
    }

    public class BindMobileResponse : ResponseModel<BindMobileCModel>
    {

    }

    public class BindMobileRequest : RequestModel, ISearchKey
    {
        /// <summary>
        /// 手机号
        /// </summary>
        public string Mobile { get; set; }
        /// <summary>
        /// 商场ID
        /// </summary>
        public long MallID { get; set; }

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

        public string VCode { get; set; }

        /// <summary>
        /// 短信验证码类型
        /// </summary>
        public SMSType SMSType { get; set; }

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
        /// 国际手机号区号
        /// </summary>
        public string InternationalMobileCode { get; set; }

        public string GetSearchKey()
        {
            return string.Format("mid:{0},mobile:{1}", MallID.ToString(), Mobile);
        }
    }
}