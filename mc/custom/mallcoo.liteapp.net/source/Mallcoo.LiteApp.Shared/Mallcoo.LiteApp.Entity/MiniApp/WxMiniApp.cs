using Mallcoo.LiteApp.Enum;
using MongoDB.Bson.Serialization.Attributes;
using Repository.IEntity;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mallcoo.LiteApp.Entity
{
    /// <summary>
    /// 小程序
    /// </summary>
    [BsonIgnoreExtraElements]
    public class WxMiniApp : BaseEntity, IAutoIncr<long>
    {
        /// <summary>
        /// 小程序ID
        /// </summary>
        [BsonId]
        public long ID { get; set; }

        /// <summary>
        /// Icon url
        /// </summary>
        public string Icon { get; set; }

        /// <summary>
        /// appid
        /// </summary>
        public string AppID { get; set; }

        /// <summary>
        /// 小程序的名称
        /// </summary>
        public string Name { get; set; }

        /// <summary>
        /// 当前生产环境的版本
        /// </summary>
        public string Version { get; set; }

        /// <summary>
        /// 冗余当前小程序的版本
        /// </summary>
        public string CurrentVersion { get; set; }

        /// <summary>
        /// 冗余当前状态
        /// </summary>
        public ReleaseState CurrentState { get; set; }

        /// <summary>
        /// 商场ID
        /// </summary>
        public long MallID { get; set; }

        /// <summary>
        /// 商城的名称
        /// </summary>
        public string MallName { get; set; }

        /// <summary>
        /// 冗余字段，是否是回滚
        /// </summary>
        public bool IsRevert { get; set; }

        /// <summary>
        /// 模板ID
        /// </summary>
        public long TemplateID { get; set; }

        /// <summary>
        /// 开放平台小程序ID
        /// </summary>
        public long Op_TemplateID { get; set; }

        /// <summary>
        /// 小程序配置
        /// </summary>
        public long ConfigID { get; set; }

        /// <summary>
        /// 审核相关提示
        /// </summary>
        public string Remark { get; set; }

        /// <summary>
        /// 小程序配置项
        /// </summary>
        public Dictionary<string, string> ConfigParams { get; set; }

        /// <summary>
        /// 可见性
        /// </summary>
        public bool? IsVisibility { get; set; }

        /// <summary>
        /// 小程序绑定商场数据
        /// </summary>
        public List<MallData> Malls { get; set; }

        /// <summary>
        /// 是否允许模板跳转小程序
        /// </summary>
        public bool? IsCanJump { get; set; }

        /// <summary>
        /// 是否加入自动升级计划
        /// </summary>
        public bool IsJoinAutoUpgrade { get; set; }

        /// <summary>
        /// 自动升级计划批次
        /// </summary>
        public int AutoUpgradeBatch { get; set; }

        /// <summary>
        /// 是否申请了小程序直播插件
        /// </summary>
        public bool IsAppliedLive { get; set; }

        /// <summary>
        /// 版本类型，定制版，标准版
        /// </summary>
        public VersionType VersionType { get; set; }

        /// <summary>
        /// 发布类型 正式和测试
        /// </summary>
        public ReleaseType ReleaseType { get; set; }

        /// <summary>
        /// 用户协议版本，确定是否要更新
        /// </summary>
        public int PrivacyVersion { get; set; }

        /// <summary>
        /// 隐私接口申请
        /// </summary>
        public List<PrivacyInterfaceApply> PrivacyInterfaceApply { get; set; }

        /// <summary>
        /// 申请隐私接口是否成功
        /// </summary>
        public bool PrivacyInterfaceApplySuccess { get; set; }

        /// <summary>
        /// 订单中心页面地址
        /// </summary>
        public string OrderCenterPage { get; set; }

        /// <summary>
        /// 排除的AppId
        /// </summary>
        public List<string> ExceptPluginList { get; set; }
    }

    public class MallData
    {
        public int MallId { get; set; }
        public string MallName { get; set; }
    }

    /// <summary>
    /// 隐私协议申请
    /// </summary>
    public class PrivacyInterfaceApply
    {
        /// <summary>
        /// 接口名称
        /// </summary>
        public string ApiName { get; set; }

        /// <summary>
        /// 申请时间
        /// </summary>
        public string ApplyTime { get; set; }

        /// <summary>
        /// api描述
        /// </summary>
        public string ApiDesc { get; set; }
        /// <summary>
        /// 接口状态，该字段发起申请后才会有
        /// 状态码	说明
        /// 1:待申请开通
        /// 2:无权限
        /// 3:申请中
        /// 4:申请失败
        /// 5:已开通
        /// </summary>
        public string Status { get; set; }
        /// <summary>
        /// 申请单号，该字段发起申请后才会有
        /// </summary>
        public string AuditId { get; set; }
        /// <summary>
        /// 申请被驳回原因或者无权限，该字段申请驳回时才会有
        /// </summary>
        public string FailReason { get; set; }


    }
}
