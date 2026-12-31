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
        /// 手机号
        /// </summary>
        public string Mobile { get; set; }

        /// <summary>
        /// 昵称
        /// </summary>
        public string NickName { get; set; }
    }

    public class BindMobileResponse : ResponseModel<BindMobileCModel>
    {

    }

    public class BindMobileRequest : RequestModel,ISearchKey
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

        public string GetSearchKey()
        {
            return string.Format("mid:{0},mobile:{1}", MallID.ToString(), Mobile);
        }
    }

    public class BindMobileRequestV2 : RequestModel, ISearchKey
    {
        //
        // 摘要:
        //     手机号
        public string Mobile { get; set; }
        /// <summary>
        /// 商场ID
        /// </summary>
        public long MallID { get; set; }

        #region 第三方平台用户ID

        /// <summary>
        /// 平台类型
        /// </summary>
        public SNSType SNSType { get; set; }
        #endregion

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

        public string GetSearchKey()
        {
            return string.Format("mid:{0},mobile:{1}", MallID.ToString(), Mobile);
        }
    }

    public class UserBindMobileRequestV2 : RequestModel, ISearchKey
    {

        /// <summary>
        /// 加密手机号数据
        /// </summary>
        public string EncryptedData { get; set; }

        /// <summary>
        /// 加密iv
        /// </summary>
        public string Iv { get; set; }

        /// <summary>
        /// 商场ID
        /// </summary>
        public long MallID { get; set; }

        /// <summary>
        /// 小程序AppID
        /// </summary>
        public string MiniAppID { get; set; }

        /// <summary>
        /// 手机号获取凭证
        /// </summary>
        public string Code { get; set; }

        /// <summary>
        /// 平台类型
        /// </summary>
        public SNSType SNSType { get; set; }

        public string GetSearchKey()
        {
            return string.Format("mid:{0},mobile:{1}", MallID.ToString(), EncryptedData);
        }
    }
}
