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
    public class ChangeMobileCheckCModel
    {
        /// <summary>
        /// 是否已存在手机号
        /// </summary>
        public bool IsMobileHas { get; set; }
        /// <summary>
        /// 验证码是否发送成功
        /// </summary>
        public bool IsSendCode { get; set; }
        /// <summary>
        /// 验证码验证成功
        /// </summary>
        public bool IsCodeSuccess { get; set; }
    }

    #region 发送短信验证码 CheckChangeMobileSendRequest
    /// <summary>
    /// 发送短信验证码
    /// </summary>
    public class CheckChangeMobileSendRequest : RequestModel,ISearchKey
    {
        /// <summary>
        /// 新手机号
        /// </summary>
        public string Mobile { get; set; }
        /// <summary>
        /// 商场ID
        /// </summary>
        public long MallID { get; set; }
        /// <summary>
        /// 用户ID
        /// </summary>
        public long UID { get; set; }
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

        /// <summary>
        /// 京东滑块验证码验证所需参数
        /// </summary>
        public VerifySlideTokenCRequest VerifySlideTokenCRequest { get; set; }
        #endregion

        public string GetSearchKey()
        {
            return string.Format("mid:{0},mobile:{1}", MallID, Mobile);
        }
    }
    #endregion

    #region 验证短信验证码 CheckChangeMobileVCodeRequest
    /// <summary>
    /// 验证短信验证码
    /// </summary>
    public class CheckChangeMobileVCodeRequest : RequestModel,ISearchKey
    {
        /// <summary>
        /// 新手机号
        /// </summary>
        public string Mobile { get; set; }
        /// <summary>
        /// 商场ID
        /// </summary>
        public long MallID { get; set; }
        /// <summary>
        /// VCode
        /// </summary>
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

        public string GetSearchKey()
        {
            return string.Format("mid:{0},mobile:{1}", MallID, Mobile);
        }
    }
    #endregion

    public class ChangeMobileCheckResponse : ResponseModel<ChangeMobileCheckCModel>
    {

    }

    public class ChangeMobileRequest : RequestModel,ISearchKey
    {
        /// <summary>
        /// 新手机号
        /// </summary>
        public string Mobile { get; set; }
        /// <summary>
        /// 商场ID
        /// </summary>
        public long MallID { get; set; }
        /// <summary>
        /// 用户ID
        /// </summary>
        public long UID { get; set; }
        /// <summary>
        ///修改人ID
        /// </summary>
        public long UpdatorID { get; set; }

        /// <summary>
        ///修改人
        /// </summary>
        public string Updator { get; set; }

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
            return string.Format("mid:{0},mobile:{1}", MallID, Mobile);
        }
    }

}
