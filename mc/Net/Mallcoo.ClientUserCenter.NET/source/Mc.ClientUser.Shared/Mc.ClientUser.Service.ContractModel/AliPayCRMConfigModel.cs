using Mc.ClientUser.Enum;
using Mc.Mall.Enum;
using Raven.Rpc.IContractModel;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace Mc.ClientUser.Service.ContractModel
{
    /// <summary>
    /// 支付宝会员卡配置Model
    /// </summary>
    public class AliPayCRMConfigModel
    {
        /// <summary>
        /// 商场ID
        /// </summary>
        public long MallID { get; set; }

        /// <summary>
        /// 卡号展示方式（二维码|1，条形码|2）
        /// </summary>
        public int CardNoShowWays { get; set; }
        /// <summary>
        /// 自定义卡名称
        /// </summary>
        public string DiyCardTitle { get; set; }

        /// <summary>
        /// 是否自定义卡Title
        /// </summary>
        public bool IsDiyCardTitile { get; set; }

        /// <summary>
        /// 是否显示信息栏
        /// </summary>
        public bool IsShowInfoBar { get; set; }
        /// <summary>
        /// 信息栏展示内容（等级|1，积分|2）
        /// </summary>
        public List<int> InfoShowContent { get; set; }
        /// <summary>
        /// 自定义入口列表
        /// </summary>
        public List<SysFunctionResModel> SysFunctionResList { get; set; }
        /// <summary>
        /// 卡行动点列表
        /// </summary>
        public List<SysFunctionResModel> SysFunctionResActionList { get; set; }
        /// <summary>
        /// 外部权益列表
        /// </summary>
        public List<SysFunctionResPrivilegeModel> SysFunctionResPrivilegeList { get; set; }
        /// <summary>
        /// 是否默认口碑开卡完成跳转页
        /// 2020-09-28 字段弃用
        /// </summary>
        public bool IsDefaultRedirect { get; set; }
        /// <summary>
        /// 口碑开卡完成跳转页面
        /// </summary>
        public Enum.AliPayOpenCardRedirectType KouBeiOpenCardRedirect { get; set; }
        /// <summary>
        /// 自定义跳转地址
        /// </summary>
        public string RedirectUrl { get; set; }

        #region 支付宝云mall配置
        /// <summary>
        /// 是否默认支付宝云mall开卡完成跳转页
        /// 2020-09-28 字段弃用
        /// </summary>
        public bool IsCloudMallDefaultRedirect { get; set; }
        /// <summary>
        /// 支付宝云Mall开卡完成跳转页
        /// </summary>
        public Enum.AliPayOpenCardRedirectType CloudMallOpenCardRedirect { get; set; }
        /// <summary>
        /// 支付宝云mall自定义跳转地址
        /// </summary>
        public string CloudMallRedirectUrl { get; set; }
        /// <summary>
        /// 支付宝开卡组件配置集合
        /// </summary>
        public List<AliPayOpenCardFieldConfigModel> AliPayOpenCardFieldList { get; set; }
        /// <summary>
        /// 3.1 统一背景图 URL
        /// </summary>
        public string UnifiedBackgroundImage { get; set; }
        #endregion
    }

    public class SysFunctionResModel
    {
        /// <summary>
        ///编号
        /// </summary>
        public long ID { get; set; }
        /// <summary>
        /// 系统功能资源ID
        /// </summary>
        public long SysfunctionResID { get; set; }
        /// <summary>
        /// 名称
        /// </summary>
        public string Name { get; set; }
        /// <summary>
        /// 系统功能结果描述，如优惠>优惠分类>餐饮优惠，或自定义链接URL（页面上也叫打开内容）
        /// </summary>
        public string ResDesc { get; set; }
    }

    public class SysFunctionResPrivilegeModel
    {
        /// <summary>
        ///编号
        /// </summary>
        public long ID { get; set; }
        /// <summary>
        /// 系统功能资源ID
        /// </summary>
        public long SysfunctionResID { get; set; }
        /// <summary>
        /// 权益标题
        /// </summary>
        public string Name { get; set; }
        /// <summary>
        /// 权益描述
        /// </summary>
        public string PrivilegeDesc { get; set; }
        /// <summary>
        /// 权益开始时间
        /// </summary>
        public DateTime PrivilegeStartTime { get; set; }
        /// <summary>
        /// 权益结束时间
        /// </summary>
        public DateTime PrivilegeEndTime { get; set; }
        /// <summary>
        /// 系统功能结果描述，如优惠>优惠分类>餐饮优惠，或自定义链接URL（页面上也叫打开内容）
        /// </summary>
        public string ResDesc { get; set; }
    }

    /// <summary>
    /// 支付宝开卡组件
    /// </summary>
    public class AliPayOpenCardFieldConfigModel
    {
        /// <summary>
        /// 字段
        /// </summary>
        public Enum.AliPayOpenCardField Field { get; set; }
        /// <summary>
        /// 是否开卡字段
        /// </summary>
        public bool IsOpenCard { get; set; }
        /// <summary>
        /// 是否必填
        /// </summary>
        public bool IsMust { get; set; }
    }

    public class GetAliPayCRMConfigRequest : RequestModel
    {
        /// <summary>
        /// 商场ID
        /// </summary>
        public long MallID { get; set; }
    }

    public class GetAliPayCRMConfigResponse : ResponseModel<AliPayCRMConfigModel>
    {

    }

    #region LoginAliPayMini
    /// <summary>
    /// 支付宝小程序用户登录
    /// </summary>
    public class AliPayMiniUserLoginCModel
    {
        /// <summary>
        /// 用户ID
        /// </summary>
        public long UserID { get; set; }

        /// <summary>
        /// MallID
        /// </summary>
        public long MallID { get; set; }

        /// <summary>
        /// 登陆Token
        /// </summary>
        public string Token { get; set; }

        /// <summary>
        ///项目类型
        /// </summary>
        public long ProjectType { get; set; }

        /// <summary>
        /// 手机号
        /// </summary>
        public string Mobile
        {
            get
            {
                if (!string.IsNullOrWhiteSpace(_Mobile) && _Mobile.StartsWith("Phone"))
                {
                    return "";
                }

                return _Mobile;
            }

            set { _Mobile = value; }
        }
        /// <summary>
        ///手机号
        /// </summary>
        private string _Mobile { get; set; }

    }
    public class LoginAliPayMiniRequest : RequestModel, ISearchKey
    {
        /// <summary>
        /// 商场ID
        /// </summary>
        public long MallID { get; set; }
        /// <summary>
        /// 支付宝小程序OpenID
        /// </summary>
        public string MiniOpenID { get; set; }
        /// <summary>
        /// 授权的令牌
        /// </summary>
        public string AccessToken { get; set; }
        /// <summary>
        ///轻UID
        /// </summary>
        public string LightUID { get; set; }
        /// <summary>
        /// 支付宝小程序AppID
        /// </summary>
        public string AppID { get; set; }
        /// <summary>
        /// IP地址
        /// </summary>
        public string IP { get; set; }

        public string GetSearchKey()
        {
            return string.Format("mid:{0},miniopenid:{1},accesstoken:{2}", MallID.ToString(), MiniOpenID,AccessToken);
        }
    }

    public class LoginAliPayMiniResponse : ResponseModel<AliPayMiniUserLoginCModel>
    { 
        
    }
    #endregion

    #region GroupLoginWX
    public class GroupLoginAliPayMiniRequest : RequestModel, ISearchKey
    {
        /// <summary>
        /// MallID
        /// </summary>
        public long MallID { get; set; }
        /// <summary>
        /// OauthID(OpenID)
        /// </summary>
        public string OauthID { get; set; }
        /// <summary>
        /// 关联用户ID
        /// </summary>
        public long UserID { get; set; }
        /// <summary>
        /// 支付宝小程序AppID
        /// </summary>
        public string AppID { get; set; }
        public string GetSearchKey()
        {
            return string.Format("mid:{0},uid:{1}", MallID.ToString(), UserID.ToString());
        }
    }
    #endregion

    #region AliPayCardNotify
    public class AliPayCardNotifyRequest : RequestModel, ISearchKey
    {
        public long MallCardSNSID { get; set; }
        public string AliPayTargetTemplateID { get; set; }
        public DateTime? AliPayDeleteTaskCreateTime { get; set; }
        /// <summary>
        /// 商场ID
        /// </summary>
        public long MallID { get; set; }
        /// <summary>
        /// 用户ID
        /// </summary>
        public long UserID { get; set; }
        /// <summary>
        /// 动作：1，新增；2修改;3 删除
        /// </summary>
        public int Act { get; set; }
        /// <summary>
        /// 用户授权token
        /// </summary>
        public string AuthToken { get; set; }
        /// <summary>
        /// 第三方平台用户ID
        /// </summary>
        public string OpenID { get; set; }
        /// <summary>
        /// 第三方平台用户ID-(删除会员卡操作时需要，不可以删除这个OpenID关联的卡)
        /// </summary>
        public string NotDelOpenID { get; set; }
        /// <summary>
        /// 平台类型
        /// </summary>
        public SNSType SNSType { get; set; }
        /// <summary>
        /// 变更积分
        /// </summary>
        public double Bonus { get; set; }
        /// <summary>
        /// 外部单号
        /// </summary>
        public string RefID { get; set; }

        public string GetSearchKey()
        {
            return string.Format("mid:{0}", MallID);
        }
    }
    #endregion

    #region AliPayAutoIntegralAuth
    /// <summary>
    /// 支付宝自动积分授权实体
    /// </summary>
    public class AliPayAutoIntegralAuthCModel
    {
        /// <summary>
        /// 商场ID
        /// </summary>
        public long MallID { get; set; }
        /// <summary>
        /// 支付宝小程序AppID
        /// </summary>
        public string AppID { get; set; }

        /// <summary>
        /// 猫酷用户ID
        /// </summary>
        public long UserID { get; set; }

        /// <summary>
        /// 支付宝用户ID
        /// </summary>
        public string OpenID { get; set; }
    }

    public class AliPayAutoIntegralAuthRequest:RequestModel
    {
        /// <summary>
        /// 支付宝小程序AppID
        /// </summary>
        public string AppID { get; set; }

        /// <summary>
        /// 猫酷商场ID
        /// </summary>
        public long MallID { get; set; }

        /// <summary>
        /// 支付宝用户ID
        /// </summary>
        public string OpenID { get; set; }

        /// <summary>
        /// 猫酷用户ID
        /// </summary>
        public long UserID { get; set; }
    }

    public class GetAliPayAutoIntegralAuthRequest : RequestModel
    {
        /// <summary>
        /// 支付宝小程序AppID
        /// </summary>
        public string AppID { get; set; }

        /// <summary>
        /// 猫酷商场ID
        /// </summary>
        public long MallID { get; set; }

        /// <summary>
        /// 支付宝用户ID
        /// </summary>
        public string OpenID { get; set; }
    }

    public class GetAliPayAutoIntegralAuthResponse : ResponseModel<AliPayAutoIntegralAuthCModel>
    {
        
    }

    public class DelAliPayAutoIntegralAuthRequest : RequestModel
    {
        /// <summary>
        /// 支付宝小程序AppID
        /// </summary>
        public string AppID { get; set; }

        /// <summary>
        /// 猫酷商场ID
        /// </summary>
        public long MallID { get; set; }

        /// <summary>
        /// 支付宝用户ID
        /// </summary>
        public string OpenID { get; set; }
    }
    #endregion

    #region AliPayBonusClearSendMeassgeTask
    /// <summary>
    /// 添加支付宝积分清零消息发送任务
    /// </summary>
    public class AddAliPayBonusClearSendMeassgeTaskRequest : RequestModel
    {
        /// <summary>
        /// 集团ID
        /// </summary>
        public long GroupID { get; set; }
        /// <summary>
        /// 项目ID
        /// </summary>
        public long MallID { get; set; }
        /// <summary>
        /// 用户中心ID
        /// </summary>
        public long UID { get; set; }
        /// <summary>
        /// 用户外部编号
        /// </summary>
        public string UserRefId { get; set; }
        /// <summary>
        /// 手机号
        /// </summary>
        public string Mobile { get; set; }
        /// <summary>
        /// 会员卡号
        /// </summary>
        public string CardNo { get; set; }
        /// <summary>
        /// 当前积分
        /// </summary>
        public double CurrentBonus { get; set; }
        /// <summary>
        /// 变动积分
        /// </summary>
        public double ChangeBonus { get; set; }
        /// <summary>
        /// 变动时间
        /// </summary>
        public string ChangeTime { get; set; }
        /// <summary>
        /// 积分事件
        /// </summary>
        public int BonusEvent { get; set; }
        /// <summary>
        /// 消息发送时间
        /// </summary>
        public DateTime? SendTime { get; set; }
        /// <summary>
        /// 备注
        /// </summary>
        public string Remark { get; set; }
    }
    #endregion
}
