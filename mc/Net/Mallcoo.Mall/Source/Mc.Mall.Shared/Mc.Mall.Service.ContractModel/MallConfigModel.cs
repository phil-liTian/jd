using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Mall.Service.ContractModel
{
    public class MallConfigModel : RequestModel
    {
        public bool IsRegVerifiCode { get; set; }

        public bool IsUseBlockMap { get; set; }

        public bool IsUseFengMap { get; set; }

        public bool IsCheckPhoneForLogin { get; set; }

        /// <summary>
        /// 第三方地图URL
        /// </summary>
        public string ThirdMapUrl { get; set; }

        /// <summary>
        /// 地图类型编号
        /// </summary>
        public string ModuleCode { get; set; }

        #region 创互小程序插件

        /// <summary>
        /// 小程序插件版本
        /// </summary>
        public string LiteAppPluginVersion { get; set; }

        /// <summary>
        /// 小程序插件AppID
        /// </summary>
        public string LiteAppPluginAppID { get; set; }

        /// <summary>
        /// 小程序插件Url
        /// </summary>
        public string LiteAppPluginUrl { get; set; }

        /// <summary>
        /// H5Url
        /// </summary>
        public string H5Url { get; set; }
        #endregion

        #region 是否支持国际手机号
        /// <summary>
        /// 是否支持国际手机号
        /// </summary>
        public bool IsInternationalMobileNumber { get; set; }
        /// <summary>
        /// 国际手机代码ID集合
        /// </summary>
        public List<long> InternationalMobileIDList { get; set; }
        #endregion

        /// <summary>
        /// 允许更换手机号
        /// </summary>
        public bool IsAllowChangeMobile { get; set; }
        /// <summary>
        /// 允许切换账号
        /// </summary>
        public bool IsChangeAccount { get; set; }

        #region 核销口令

        /// <summary>
        /// 是否开启核销口令
        /// </summary>
        public bool HasPasswordForVerify;

        /// <summary>
        /// 核销口令(不可重复,字母加数字，最多12个)
        /// </summary>
        public string PasswordForVerify;

        #endregion

        /// <summary>
        /// 是否集团商场
        /// </summary>
        public bool IsGroup { get; set; }
        /// <summary>
        /// 第三方授权登录(1:招商APP)
        /// </summary>
        public List<int> OauthLogin { get; set; }
    }

    public class GetMallConfigRequest : RequestModel
    {
        /// <summary>
        /// 商场ID
        /// </summary>
        public long MallID { get; set; }
    }

    public class GetMallConfigResponse : ResponseModel<MallConfigModel>
    {

    }
}
