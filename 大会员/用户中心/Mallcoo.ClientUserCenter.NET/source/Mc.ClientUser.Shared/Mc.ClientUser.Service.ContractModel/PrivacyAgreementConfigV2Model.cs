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
    public class PrivacyAgreementConfigNewModel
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
    public class PrivacyAgreementNewModel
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
    }

    /// <summary>
    /// 隐私自定义协议2.0实体
    /// </summary>
    public class PrivacyCustomAgreementNewModel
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
    public class GetNewPrivacyAgreementModel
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
        /// 隐私提示文案
        /// </summary>
        public string PrivacyTipsContent { get; set; }
        /// <summary>
        /// 自定义协议2.0
        /// </summary>
        public List<PrivacyCustomAgreementNewModel> CustomUserAgreementList { get; set; }
    }
    public class GetNewPrivacyAgreementRequest : RequestModel
    {
        /// <summary>
        ///商场ID
        /// </summary>
        public long MallID { get; set; }
    }

    public class GetNewPrivacyAgreementResponse : ResponseModel<GetNewPrivacyAgreementModel>
    {

    }
    #endregion

    #region GetPrivacyAgreementContent
    /// <summary>
    /// 隐私协议内容Model
    /// </summary>
    public class PrivacyAgreementContentModel
    {
        /// <summary>
        /// 协议内容
        /// </summary>
        public string AgreementContent { get; set; }
    }
    public class GetPrivacyAgreementContentRequest : RequestModel
    {
        /// <summary>
        /// 商场ID
        /// </summary>
        public long MallID { get; set; }
        /// <summary>
        /// 协议ID
        /// </summary>
        public long ID { get; set; }
        /// <summary>
        /// 1:商场协议；2:集团协议
        /// </summary>
        public int Type { get; set; }
        /// <summary>
        /// 协议显示模式（0:标准，1:自定义，2:自定义2.0）
        /// </summary>
        public int AgreementShowType { get; set; }
    }

    public class GetPrivacyAgreementContentResponse : ResponseModel<PrivacyAgreementContentModel>
    {

    }
    #endregion
}
