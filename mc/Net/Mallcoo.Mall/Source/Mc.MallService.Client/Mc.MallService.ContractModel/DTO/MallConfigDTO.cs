using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.Serialization;
using System.Text;
using System.Threading.Tasks;

namespace Mc.MallService.ContractModel.DTO
{
    /// <summary>
    /// 商场配置信息
    /// </summary>
    [DataContract]
    public class MallConfigDTO
    {
        /// <summary>
        /// 商场ID
        /// </summary>
        [DataMember(Name = "mallId")]
        public long MallId { get; set; }

        /// <summary>
        /// 注册是否需要图形验证码
        /// </summary>
        [DataMember(Name = "isRegVerifiCode")]
        public bool IsRegVerifiCode { get; set; }

        /// <summary>
        /// 是否使用街区地图
        /// </summary>
        [DataMember(Name = "isUseBlockMap")]
        public bool IsUseBlockMap { get; set; }

        /// <summary>
        /// 是否使用蜂鸟地图
        /// </summary>
        [DataMember(Name = "isUseFengMap")]
        public bool IsUseFengMap { get; set; }

        /// <summary>
        /// 第三方地图URL
        /// </summary>
        [DataMember(Name = "thirdMapUrl")]
        public string ThirdMapUrl { get; set; }

        /// <summary>
        /// 是否开启猫管家登录手机号验证
        /// </summary>
        [DataMember(Name = "isCheckPhoneForLogin")]
        public bool IsCheckPhoneForLogin { get; set; }

        /// <summary>
        /// 是否支持国际手机号
        /// </summary>
        [DataMember(Name = "isInternationalMobileNumber")]
        public bool IsInternationalMobileNumber { get; set; }

        /// <summary>
        /// 国际手机代码ID集合
        /// </summary>
        [DataMember(Name = "internationalMobileIdList")]
        public List<long> InternationalMobileIdList { get; set; }

        /// <summary>
        /// 是否允许更换手机号
        /// </summary>
        [DataMember(Name = "isAllowChangeMobile")]
        public bool IsAllowChangeMobile { get; set; }

        /// <summary>
        /// 是否允许切换账号
        /// </summary>
        [DataMember(Name = "isChangeAccount")]
        public bool IsChangeAccount { get; set; }


        /// <summary>
        /// 是否开启核销口令
        /// </summary>
        [DataMember(Name = "hasPasswordForVerify")]
        public bool HasPasswordForVerify { get; set; }


        /// <summary>
        /// 核销口令(不可重复,字母加数字，最多12个)
        /// </summary>
        [DataMember(Name = "passwordForVerify")]
        public string PasswordForVerify { get; set; }

        /// <summary>
        /// 是否集团商场
        /// </summary>
        [DataMember(Name = "isGroup")]

        public bool IsGroup { get; set; }

        /// <summary>
        /// 第三方授权登录
        /// </summary>
        [DataMember(Name = "oauthLogin")]
        public List<int> OAuthLogin { get; set; }

    }
}
