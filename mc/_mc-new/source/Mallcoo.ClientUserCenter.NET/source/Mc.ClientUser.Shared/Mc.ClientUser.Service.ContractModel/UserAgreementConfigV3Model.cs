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
    public class UserAgreementConfigNewModel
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
    public class UserAgreementNewModel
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
    }

    /// <summary>
    /// 自定义协议2.0实体
    /// </summary>
    public class CustomAgreementNewModel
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
        /// 是否强制确认
        /// </summary>
        public bool IsForcedConfirmation { get; set; }
        /// <summary>
        /// 是否默认选中
        /// </summary>
        public bool IsDefultChecked { get; set; }
        /// <summary>
        /// 权重
        /// </summary>
        public long Weight { get; set; }
    }

    #region GetUserAgreementConfig
    public class GetNewUserAgreementConfigModel
    {
        /// <summary>
        /// 商场ID
        /// </summary>
        public long MallID { get; set; }
        /// <summary>
        /// 1:商场协议；2:集团协议
        /// </summary>
        public int Type { get; set; }
        /// <summary>
        /// 是否开启用户协议
        /// </summary>
        public bool IsOpenUserAgreement { get; set; }
        /// <summary>
        /// 用户协议（当前生效的）
        /// </summary>
        public UserAgreementNewModel UserAgreement { get; set; }
        /// <summary>
        /// 自定义协议2.0
        /// </summary>
        public List<CustomAgreementNewModel> CustomUserAgreementList { get; set; }
        /// <summary>
        /// 构造函数
        /// </summary>
        public GetNewUserAgreementConfigModel()
        {
            Type = 1;
        }
    }
    public class GetNewUserAgreementConfigRequest : RequestModel
    {
        /// <summary>
        ///商场ID
        /// </summary>
        public long MallID { get; set; }
    }

    public class GetNewUserAgreementConfigResponse : ResponseModel<GetNewUserAgreementConfigModel>
    {

    }
    #endregion

    #region UserAgreementConfirm
    public class UserAgreementConfirmV3Request : RequestModel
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
        /// 是否确认自定义协议2.0
        /// </summary>
        public bool IsConfirmationCustomAgreement { get; set; }
        /// <summary>
        /// 确认的自定义协议ID集合
        /// </summary>
        public List<long> CustomAgreementIDList { get; set; }
    }
    #endregion
    #region CheckUserAgreementConfirm
    public class CheckUserAgreementConfirmNewModel
    {
        /// <summary>
        /// 是否需要确认
        /// </summary>
        public bool IsNeedConfirmation { get; set; }
        /// <summary>
        /// 1:商场协议；2:集团协议
        /// </summary>
        public int Type { get; set; }
        /// <summary>
        /// 用户协议（当前生效的）
        /// </summary>
        public UserAgreementNewModel UserAgreement { get; set; }
        /// <summary>
        /// 自定义协议2.0
        /// </summary>
        public List<CustomAgreementNewModel> CustomUserAgreementList { get; set; }
        /// <summary>
        /// 构造函数
        /// </summary>
        public CheckUserAgreementConfirmNewModel()
        {
            Type = 1;
        }
    }
    public class NewCheckUserAgreementConfirmRequest : RequestModel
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
    public class NewCheckUserAgreementConfirmResponse : ResponseModel<CheckUserAgreementConfirmNewModel>
    {

    }
    #endregion
    #region UserAgreementConfirm
    public class NewUserAgreementConfirmRequest : RequestModel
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
        /// 用户ID
        /// </summary>
        public long UserID { get; set; }
        /// <summary>
        /// 是否确认自定义协议2.0
        /// </summary>
        public bool IsConfirmationCustomAgreement { get; set; }
        /// <summary>
        /// 确认的自定义协议ID集合
        /// </summary>
        public List<long> CustomAgreementIDList { get; set; }
    }
    #endregion

    /// <summary>
    /// 用户协议内容Model
    /// </summary>
    public class AgreementContentModel
    {
        /// <summary>
        /// 协议内容
        /// </summary>
        public string AgreementContent { get; set; }
        /// <summary>
        /// 用户隐私协议内容（标准版1.0使用）
        /// </summary>
        public string PrivacyAgreementContent { get; set; }
    }

    public class GetUserAgreementContentRequest : RequestModel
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

    public class GetUserAgreementContentResponse : ResponseModel<AgreementContentModel>
    {

    }
}
