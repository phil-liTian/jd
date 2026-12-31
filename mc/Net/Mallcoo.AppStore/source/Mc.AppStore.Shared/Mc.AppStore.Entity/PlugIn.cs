using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using MongoDB.Bson.Serialization.Attributes;
using Repository.IEntity;
using Mc.AppStore.Code;
using Mc.Mall.Enum;

namespace Mc.AppStore.Entity
{
    /// <summary>
    /// 插件基础信息
    /// </summary>
    [BsonIgnoreExtraElements]
    public class Plugin : IAutoIncr<long>
    {
        /// <summary>
        /// 主键
        /// </summary>
        [BsonId]
        public long ID { get; set; }

        /// <summary>
        /// 插件名称
        /// </summary>
        public string Name { get; set; }

        /// <summary>
        /// 插件序列号
        /// </summary>
        public string SerialNo { get; set; }

        /// <summary>
        /// 应用管理URL
        /// </summary>
        public string Url { get; set; }

        /// <summary>
        /// 应用体验URL
        /// </summary>
        public string CUrl { get; set; }

        /// <summary>
        /// 是否体验二维码(废弃)
        /// </summary>
        public bool IsExperienceQRCode { get; set; }

        /// <summary>
        /// 体验类型 0|无 1|H5 2|小程序
        /// </summary>
        public ExperienceType ExperienceType { get; set; }

        /// <summary>
        /// 小程序类型 1|猫酷 2|第三方 
        /// </summary>
        public AppletType AppletType { get; set; }

        /// <summary>
        /// 小程序AppID
        /// </summary>
        public string AppletsAppID { get; set; }

        /// <summary>
        /// 小程序原始账号ID
        /// </summary>
        public string AppletsAccountID { get; set; }
        
        /// <summary>
        /// 小程序页面路径
        /// </summary>
        public string AppletsUrl { get; set; }

        /// <summary>
        /// 插件配图
        /// </summary>
        public string Photo { get; set; }

        /// <summary>
        /// 插件简介
        /// </summary>
        public string Introduction { get; set; }

        /// <summary>
        /// 权重
        /// </summary>
        public int Rank { get; set; }

        /// <summary>
        /// 试用时间(试用期间免费,0表示不支持试用)
        /// </summary>
        public int FreeDays { get; set; }

        /// <summary>
        /// 购买方式
        /// </summary>
        public string BuyDesc { get; set; }

        /// <summary>
        /// 插件详细描述
        /// </summary>
        public string Description { get; set; }

        /// <summary>
        /// 状态
        /// </summary>
        public PlugInStatus Status { get; set; }

        /// <summary>
        /// 开发者
        /// </summary>
        public DeveloperInfo PluginDeveloper { get; set; }

        /// <summary>
        /// 密钥
        /// </summary>
        public AppKey AppKey { get; set; }

        /// <summary>
        /// 备注
        /// </summary>
        public string Remark { get; set; }

        /// <summary>
        ///记录创建时间
        /// </summary>
        [BsonDateTimeOptions(Kind = DateTimeKind.Local)]
        public DateTime CreateTime { get; set; }

        /// <summary>
        /// 创建人ID
        /// </summary>
        public long CreatorID { get; set; }

        /// <summary>
        /// 创建人
        /// </summary>
        public string Creator { get; set; }

        /// <summary>
        /// 最后一次修改时间
        /// </summary>
        [BsonDateTimeOptions(Kind = DateTimeKind.Local)]
        public DateTime UpdateTime { get; set; }

        /// <summary>
        /// 修改人ID
        /// </summary>
        public long UpdatorID { get; set; }

        /// <summary>
        /// 修改人
        /// </summary>
        public string Updator { get; set; }

        /// <summary>
        /// 插件类型ID
        /// </summary>
        public string PluginTypeID { get; set; }

        /// <summary>
        /// 插件类型名称
        /// </summary>
        public string PluginTypeName { get; set; }

        /// <summary>
        /// 二级插件类型ID
        /// </summary>
        public string SubPluginTypeID { get; set; }

        /// <summary>
        /// 二级插件类型名称
        /// </summary>
        public string SubPluginTypeName { get; set; }

        /// <summary>
        /// 定价方式
        /// </summary>
        public Enum.AppStorePricingPattern PricingPattern { get; set; }

        /// <summary>
        /// 价格(第一次购买/年)
        /// </summary>
        public double Price { get; set; }

        /// <summary>
        /// 多少年Or多少次
        /// </summary>
        public int QuantityUnit { get; set; }

        /// <summary>
        /// 续费价格
        /// </summary>
        public  double RenewalPrice { get; set; }

        /// <summary>
        /// 多少年Or多少次（续费）
        /// </summary>
        public int RenewalQuantityUnit { get; set; }

        #region 操作手册

        /// <summary>
        /// 操作手册标题
        /// </summary>
        public string ManualTitle { get; set; }

        /// <summary>
        /// 操作手册版本时间
        /// </summary>
        [BsonDateTimeOptions(Kind = DateTimeKind.Local)]
        public DateTime? ManualVersionTime { get; set; }

        /// <summary>
        /// 操作手册正文
        /// </summary>
        public string ManualContent { get; set; }
        #endregion
    }

    /// <summary>
    /// 服务周期
    /// </summary>
    public class ServiceCycle
    {
        /// <summary>
        /// 时间
        /// </summary>
        public int ServiceCount { get; set; }

        /// <summary>
        /// 单位
        /// </summary>
        public ServiceUnit ServiceUnit { get; set; }

        /// <summary>
        /// 价格
        /// </summary>
        public double ServicePrice { get; set; }
    }

    /// <summary>
    /// 第三方开发者
    /// </summary>
    public class DeveloperInfo
    {
        /// <summary>
        /// 开发者ID
        /// </summary>
        public long ID { get; set; }

        /// <summary>
        /// 第三方名称
        /// </summary>
        public string Name { get; set; }
        /// <summary>
        /// 第三方邮箱
        /// </summary>
        public string Email { get; set; }
        /// <summary>
        /// 对接人
        /// </summary>
        public string RealName { get; set; }
        /// <summary>
        /// 对接人手机
        /// </summary>
        public string Phone { get; set; }
    }

    /// <summary>
    /// 密钥
    /// </summary>
    public class AppKey
    {
        /// <summary>
        /// AppID
        /// </summary>
        public string AppID { get; set; }
        /// <summary>
        /// 私钥
        /// </summary>
        public string PrivateKey { get; set; }
        /// <summary>
        /// 公钥
        /// </summary>
        public string PublicKey { get; set; }
    }
}
