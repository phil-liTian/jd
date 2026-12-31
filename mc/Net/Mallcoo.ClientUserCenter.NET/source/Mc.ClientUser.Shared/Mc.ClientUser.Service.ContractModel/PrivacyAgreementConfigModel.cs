using Mc.Mall.Enum;
using Raven.Rpc.IContractModel;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.ClientUser.Service.ContractModel
{
    /// <summary>
    /// 隐私协议配置实体
    /// </summary>
    public class PrivacyAgreementConfigModel
    {
        /// <summary>
        ///自增主键
        /// </summary>
        public long ID { get; set; }
        /// <summary>
        /// 商场ID
        /// </summary>
        public long MallID { get; set; }
        /// <summary>
        /// 是否开启用户协议
        /// </summary>
        public bool IsOpenUserAgreement { get; set; }
    }

    /// <summary>
    /// 隐私协议内容实体
    /// </summary>
    public class PrivacyAgreementModel
    {
        /// <summary>
        ///自增主键
        /// </summary>
        public long ID { get; set; }
        /// <summary>
        /// 商场ID
        /// </summary>
        public long MallID { get; set; }
        /// <summary>
        /// 协议名称
        /// </summary>
        public string AgreementName { get; set; }
        /// <summary>
        /// 协议版本名称
        /// </summary>
        public string AgreementVersionName { get; set; }
        /// <summary>
        /// 协议显示模式（0:标准，1:自定义，2:自定义2.0）
        /// </summary>
        public int AgreementShowType { get; set; }
        /// <summary>
        /// 自定义协议内容
        /// </summary>
        public string AgreementDiyContent { get; set; }
        /// <summary>
        /// 用户隐私协议名称
        /// </summary>
        public string PrivacyAgreementName { get; set; }
        /// <summary>
        /// 用户隐私协议内容
        /// </summary>
        public string PrivacyAgreementContent { get; set; }
    }

    /// <summary>
    /// 隐私自定义协议2.0实体
    /// </summary>
    public class PrivacyCustomAgreementModel
    {
        /// <summary>
        ///自增主键
        /// </summary>
        public long ID { get; set; }
        /// <summary>
        /// 协议版本ID
        /// </summary>
        public long AgreementVersionID { get; set; }
        /// <summary>
        /// 协议名称
        /// </summary>
        public string AgreementName { get; set; }
        /// <summary>
        /// 协议内容
        /// </summary>
        public string AgreementContent { get; set; }
        /// <summary>
        /// 提示文案前缀
        /// </summary>
        public string TipsCopywritingPrefix { get; set; }
        /// <summary>
        /// 是否含有协议内容
        /// </summary>
        public bool IsAgreementContent { get; set; }
        /// <summary>
        /// 权重
        /// </summary>
        public long Weight { get; set; }
    }

    #region GetUserAgreementConfig
    public class GetPrivacyAgreementModel
    {
        /// <summary>
        ///自增主键
        /// </summary>
        public long ID { get; set; }
        /// <summary>
        /// 1:商场协议；2:集团协议
        /// </summary>
        public int Type { get; set; }
        /// <summary>
        /// 商场ID
        /// </summary>
        public long MallID { get; set; }
        /// <summary>
        /// 协议名称
        /// </summary>
        public string AgreementName { get; set; }
        /// <summary>
        /// 协议版本名称
        /// </summary>
        public string AgreementVersionName { get; set; }
        /// <summary>
        /// 协议显示模式（0:标准，1:自定义，2:自定义2.0）
        /// </summary>
        public int AgreementShowType { get; set; }
        /// <summary>
        /// 自定义协议内容
        /// </summary>
        public string AgreementDiyContent { get; set; }
        /// <summary>
        /// 用户隐私协议名称
        /// </summary>
        public string PrivacyAgreementName { get; set; }
        /// <summary>
        /// 用户隐私协议内容
        /// </summary>
        public string PrivacyAgreementContent { get; set; }
        /// <summary>
        /// 隐私提示文案
        /// </summary>
        public string PrivacyTipsContent { get; set; }
        /// <summary>
        /// 自定义协议2.0
        /// </summary>
        public List<PrivacyCustomAgreementModel> CustomUserAgreementList { get; set; }
    }
    public class GetPrivacyAgreementRequest : RequestModel
    {
        /// <summary>
        ///商场ID
        /// </summary>
        public long MallID { get; set; }
    }

    public class GetPrivacyAgreementResponse : ResponseModel<GetPrivacyAgreementModel>
    {

    }
    #endregion

    #region PrivacyAgreementAuth
    public class PrivacyAgreementAuthRequest : RequestModel
    {
        /// <summary>
        /// 用户协议ID
        /// </summary>
        public long UserAgreementID { get; set; }
        /// <summary>
        /// 1:商场协议；2:集团协议
        /// </summary>
        public int Type { get; set; }
        /// <summary>
        /// 商场ID
        /// </summary>
        public long MallID { get; set; }
        /// <summary>
        /// 潜客ID
        /// </summary>
        public string LightUserID { get; set; }
        /// <summary>
        /// 用户ID
        /// </summary>
        public long UserID { get; set; }
        /// <summary>
        /// 数据来源-授权环境
        /// </summary>
        public DataSource DataSource { get; set; }
    }
    #endregion

    #region PrivacyAgreementRevoke
    public class PrivacyAgreementRevokeRequest : RequestModel
    {
        /// <summary>
        /// 商场ID
        /// </summary>
        public long MallID { get; set; }
        /// <summary>
        /// 用户ID
        /// </summary>
        public long UserID { get; set; }
        /// <summary>
        /// 潜客ID
        /// </summary>
        public string LightUserID { get; set; }
        /// <summary>
        /// 数据来源-撤回环境
        /// </summary>
        public DataSource DataSource { get; set; }
    }
    #endregion

    #region CheckUserPrivacyAuth
    public class CheckUserPrivacyAuthRequest : RequestModel
    {
        /// <summary>
        /// 商场ID
        /// </summary>
        public long MallID { get; set; }
        /// <summary>
        /// 用户ID
        /// </summary>
        public long UserID { get; set; }
        /// <summary>
        /// 潜客ID
        /// </summary>
        public string LightUserID { get; set; }
    }

    public class CheckUserPrivacyAuthModel
    {
        /// <summary>
        /// 是否已授权（true:已授权，无需弹窗；false:未授权，需弹窗）
        /// </summary>
        public bool IsAuthorized { get; set; }
    }

    public class CheckUserPrivacyAuthResponse : ResponseModel<CheckUserPrivacyAuthModel>
    {
    }
    #endregion
}
