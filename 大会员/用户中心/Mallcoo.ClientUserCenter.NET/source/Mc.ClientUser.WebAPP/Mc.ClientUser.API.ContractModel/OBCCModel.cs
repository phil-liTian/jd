using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.ClientUser.API.ContractModel
{
    public class OBCCModel
    {
        /// <summary>
        /// 是否存在手机
        /// </summary>
        public bool IsHasMobile { get; set; }

        /// <summary>
        /// 是否支是第三方CRM
        /// </summary>
        public bool IsThirdCRM { get; set; }

        /// <summary>
        /// 是否支持会员卡开卡
        /// </summary>
        public bool IsOpenCard { get; set; }

        /// <summary>
        /// 是否支持会员卡绑卡功能
        /// </summary>
        public bool IsBindCard { get; set; }

        /// <summary>
        /// 选卡的html代码
        /// </summary>
        public string CardHtml { get; set; }

        /// <summary>
        /// 第三方会员卡信息
        /// </summary>
        public List<ThirdCardInfo> ThirdCardList { get; set; }

        /// <summary>
        /// 选卡的相关字段集合
        /// </summary>
        public string OVList { get; set; }

        /// <summary>
        /// 开卡
        /// </summary>
        public string Html { get; set; }

        /// <summary>
        /// 开卡字段列表
        /// </summary>
        public List<MallCardFieldsSettingCModel> RequiredFieldsList { get; set; }

        /// <summary>
        /// 绑卡字段列表
        /// </summary>
        public List<MallCardFieldsSettingCModel> BindCardFieldsList { get; set; }

        /// <summary>
        /// 是否有绑卡字段列表
        /// </summary>
        public bool HaveBindCardFieldsList { get; set; }

        /// <summary>
        /// 手机号
        /// </summary>
        public string Mobile { get; set; }

        /// <summary>
        /// 是否设置密码
        /// </summary>
        public bool IsSetPwd { get; set; }

        /// <summary>
        /// 是否已存在密码
        /// </summary>
        public bool IsHasPwd { get; set; }

        /// <summary>
        /// 是否是默认用户协议内容
        /// </summary>
        public bool IsDefaultUserAgreementContent { get; set; }

        /// <summary>
        /// 是否默认选中用户协议
        /// </summary>
        public bool IsDefultCheckedUserAgreement { get; set; }

        /// <summary>
        /// 用户协议内容
        /// </summary>
        public string UserAgreementContent { get; set; }

        /// <summary>
        /// 用户协议自定义文案
        /// </summary>
        public string UserAgreementDiyDesc { get; set; }

        /// <summary>
        /// 用户协议版本 0:标准版，1：自定义文案
        /// </summary>
        public int UserAgreementVersion { get; set; }
        /// <summary>
        /// 用户协议名称
        /// </summary>
        public string UserAgreementName { get; set; }
        /// <summary>
        /// 用户隐私协议名称
        /// </summary>
        public string PrivacyAgreementName { get; set; }
        /// <summary>
        /// 用户隐私协议内容
        /// </summary>
        public string PrivacyAgreementContent { get; set; }

        /// <summary>
        /// 用户协议版本 0：不展示用户协议；1：标准版用户协议；2：自定义文案
        /// </summary>
        public int UserAgreementVer { get; set; }

        /// <summary>
        /// 是否展示图形验证码
        /// </summary>
        public bool IsRegVerifiCode { get; set; }
        /// <summary>
        /// 新用户注册说明
        /// </summary>
        public string UseRegDesc { get; set; }
        /// <summary>
        /// 注册成功提示文案
        /// </summary>
        public string RegisterSuccessTip { get; set; }

        /// <summary>
        /// 开卡成功提示文案
        /// </summary>
        public string OpenSuccsessTip { get; set; }

        #region 是否支持国际手机号
        /// <summary>
        /// 是否支持国际手机号
        /// </summary>
        public bool IsInternationalMobileNumber { get; set; }
        /// <summary>
        /// 国际手机代码集合
        /// </summary>
        public List<string> InternationalMobileCodeList { get; set; }
        #endregion

    }

    public class OBCGetRequest : RequestModel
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
        /// oid
        /// </summary>
        public string OauthID { get; set; }

        public string GetSearchKey()
        {
            return string.Format("mid:{0},mobile:{1}", MallID, Mobile);
        }
    }

    public class OBCGetResponse : ResponseModel<OBCCModel>
    {

    }
}
