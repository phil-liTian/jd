using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using MongoDB.Bson.Serialization.Attributes;
using Repository.IEntity;

namespace Mc.ClientUser.Entity.AliPay
{
    [BsonIgnoreExtraElements]
    public class AliPayCRMConfig : IAutoIncr<long>
    {
        /// <summary>
        /// 编号
        /// </summary>
        [BsonId]
        public long ID { get; set; }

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
        public bool IsDiyCardTitile{ get; set; }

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
        public List<SysFunctionRes> SysFunctionResList { get; set; }
        /// <summary>
        /// 卡行动点列表
        /// </summary>
        public List<SysFunctionRes> SysFunctionResActionList { get; set; }
        /// <summary>
        /// 外部权益列表
        /// </summary>
        public List<SysFunctionResPrivilege> SysFunctionResPrivilegeList { get; set; }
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
        public List<AliPayOpenCardFieldConfig> AliPayOpenCardFieldList { get; set; }

        /// <summary>
        /// 3.1 统一背景图 URL
        /// </summary>
        public string UnifiedBackgroundImage { get; set; }

        public string UploadedBackgroundImageUrl { get; set; }
        public string UploadedBackgroundImageId { get; set; }
        public string UploadedBackgroundImageHash { get; set; }
        [BsonDateTimeOptions(Kind = DateTimeKind.Local)]
        public DateTime? UploadedBackgroundImageTime { get; set; }
        public string UploadedLogoImageUrl { get; set; }
        public string UploadedLogoImageId { get; set; }
        public string UploadedLogoImageHash { get; set; }
        [BsonDateTimeOptions(Kind = DateTimeKind.Local)]
        public DateTime? UploadedLogoImageTime { get; set; }

        /// <summary>
        /// 支付宝支付积分倍数开关
        /// </summary>
        public bool EnableAliPayPointMultiple { get; set; }

        /// <summary>
        /// 支付宝积分过期提醒开关
        /// </summary>
        public bool EnableAliPayPointExpireNotify { get; set; }

        /// <summary>
        /// 升级状态快照
        /// </summary>
        public int UpgradeStatus { get; set; }

        /// <summary>
        /// 当前升级任务编号
        /// </summary>
        public long UpgradeTaskID { get; set; }

        public long UpgradeLeaseVersion { get; set; }

        [BsonDateTimeOptions(Kind = DateTimeKind.Local)]
        public DateTime? AliPayNextCompensationTime { get; set; }

        /// <summary>
        /// 当前生效版本
        /// </summary>
        public int CardVersion { get; set; }
        #endregion

        #region 基础字段
        /// <summary>
        ///记录创建人ID
        /// </summary>
        public long CreatorID { get; set; }

        /// <summary>
        ///创建人
        /// </summary>
        public string Creator { get; set; }
        /// <summary>
        ///修改人ID
        /// </summary>
        public long UpdatorID { get; set; }

        /// <summary>
        ///修改人
        /// </summary>
        public string Updator { get; set; }
        /// <summary>
        ///记录创建时间
        /// </summary>
        [BsonDateTimeOptions(Kind = DateTimeKind.Local)]
        public DateTime CreateTime { get; set; }

        /// <summary>
        ///最后一次修改时间
        /// </summary>
        [BsonDateTimeOptions(Kind = DateTimeKind.Local)]
        public DateTime UpdateTime { get; set; }
        #endregion

        /// <summary>
        /// 构造函数
        /// </summary>
        public AliPayCRMConfig()
        {
            CreateTime = DateTime.Now;
            UpdateTime = DateTime.Now;
            IsDefaultRedirect = true;
            IsCloudMallDefaultRedirect = true;
            CardVersion = (int)Enum.AliPayCardVersion.V3_0;
            UpgradeStatus = (int)Enum.AliPayCardUpgradeStatus.None;
        }
    }

    [BsonIgnoreExtraElements]
    public class SysFunctionResPrivilege:IAutoIncr<long>
    {
        [BsonId]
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
        [BsonDateTimeOptions(Kind = DateTimeKind.Local)]
        public DateTime PrivilegeStartTime { get; set; }
        /// <summary>
        /// 权益结束时间
        /// </summary>
        [BsonDateTimeOptions(Kind = DateTimeKind.Local)]
        public DateTime PrivilegeEndTime { get; set; }
        /// <summary>
        /// 系统功能结果描述，如优惠>优惠分类>餐饮优惠，或自定义链接URL（页面上也叫打开内容）
        /// </summary>
        public string ResDesc { get; set; }
    }

    [BsonIgnoreExtraElements]
    public class SysFunctionRes : IAutoIncr<long>
    {
        [BsonId]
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

    /// <summary>
    /// 支付宝开卡组件
    /// </summary>
    [BsonIgnoreExtraElements]
    public class AliPayOpenCardFieldConfig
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
}
