using Mc.ClientUser.Enum;
using Mc.Mall.Enum;
using Raven.Rpc.IContractModel;

namespace Mallcoo.LiteApp.ClientApp.WebSite.Models.jd
{
    public class JdUserRegisterAndLoginRequest : RequestModel, ISearchKey
    {
        #region  基础参数
        /// <summary>
        /// 商场ID
        /// </summary>
        public long MallID { get; set; }

        /// <summary>
        /// 轻UID
        /// </summary>
        public string LightUID { get; set; }

        /// <summary>
        /// APPID
        /// </summary>
        public string AppID { get; set; }

        /// <summary>
        /// 第三方平台类型
        /// </summary>
        public Mc.Mall.Enum.SNSType SNSType { get; set; }
        #endregion
        #region 授权登录
        /// <summary>
        /// Code
        /// </summary>
        public string AuthCode { get; set; }
        #endregion
        #region  手机号登录
        /// <summary>
        /// 国际手机号区号
        /// </summary>
        public string InternationalMobileCode { get; set; }
        /// <summary>
        /// 手机号码
        /// </summary>
        public string Mobile { get; set; }
        #endregion
        #region 手机验证码
        /// <summary>
        /// 短信验证码类型
        /// </summary>
        public SMSType SMSType { get; set; }
        /// <summary>
        /// 短信验证码
        /// </summary>
        public string VCode { get; set; }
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
            return string.Format("mid:{0}", MallID.ToString());
        }
    }
}
