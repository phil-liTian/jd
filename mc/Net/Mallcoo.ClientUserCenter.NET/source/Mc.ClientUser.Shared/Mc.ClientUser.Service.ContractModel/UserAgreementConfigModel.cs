using Raven.Rpc.IContractModel;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.ClientUser.Service.ContractModel
{
    /// <summary>
    /// 用户协议配置实体
    /// </summary>
    public class UserAgreementConfigModel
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
    /// 用户协议内容实体
    /// </summary>
    public class UserAgreementModel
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
        /// 协议显示模式（0:标准，1:自定义）
        /// </summary>
        public int AgreementShowType { get; set; }
        /// <summary>
        /// 协议内容
        /// </summary>
        public string AgreementContent { get; set; }
        /// <summary>
        /// 是否启用(生效)
        /// </summary>
        public bool IsEnable { get; set; }
        /// <summary>
        /// 自定义协议内容
        /// </summary>
        public string AgreementDiyContent { get; set; }
        /// <summary>
        /// 是否强制确认
        /// </summary>
        public bool IsForcedConfirmation { get; set; }
        /// <summary>
        /// 是否默认选中
        /// </summary>
        public bool IsDefultChecked { get; set; }

        /// <summary>
        /// 用户隐私协议名称
        /// </summary>
        public string PrivacyAgreementName { get; set; }
        /// <summary>
        /// 用户隐私协议内容
        /// </summary>
        public string PrivacyAgreementContent { get; set; }
    }

    #region GetUserAgreementConfig
    public class GetUserAgreementConfigModel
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
        /// <summary>
        /// 用户协议（当前生效的）
        /// </summary>
        public UserAgreementModel UserAgreement { get; set; }

    }
    public class GetUserAgreementConfigRequest : RequestModel
    {
        /// <summary>
        ///商场ID
        /// </summary>
        public long MallID { get; set; }
    }

    public class GetUserAgreementConfigResponse : ResponseModel<GetUserAgreementConfigModel>
    {

    }
    #endregion

    #region UserAgreementConfirm
    public class UserAgreementConfirmRequest : RequestModel
    {
        /// <summary>
        /// 商场ID
        /// </summary>
        public long MallID { get; set; }
        /// <summary>
        /// 用户ID
        /// </summary>
        public long UserID { get; set; }
    }
    #endregion
    #region CheckUserAgreementConfirm
    public class CheckUserAgreementConfirmModel
    {
        /// <summary>
        /// 是否需要确认
        /// </summary>
        public bool IsNeedConfirmation { get; set; }
        /// <summary>
        /// 用户协议（当前生效的）
        /// </summary>
        public UserAgreementModel UserAgreement { get; set; }
    }
    public class CheckUserAgreementConfirmRequest : RequestModel
    {
        /// <summary>
        /// 商场ID
        /// </summary>
        public long MallID { get; set; }
        /// <summary>
        /// 用户ID
        /// </summary>
        public long UserID { get; set; }
    }
    public class CheckUserAgreementConfirmResponse : ResponseModel<CheckUserAgreementConfirmModel>
    {

    }
    #endregion
}
