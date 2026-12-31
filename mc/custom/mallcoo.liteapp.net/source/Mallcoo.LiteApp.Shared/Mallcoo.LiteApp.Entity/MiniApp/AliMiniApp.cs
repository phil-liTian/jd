using Mallcoo.LiteApp.Enum;
using MongoDB.Bson.Serialization.Attributes;
using Repository.IEntity;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mallcoo.LiteApp.Entity.MiniApp
{
    /// <summary>
    /// 支付宝小程序
    /// </summary>
    [BsonIgnoreExtraElements]
    public class AliMiniApp : BaseEntity, IAutoIncr<long>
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
        /// 版本类型，定制版，标准版
        /// </summary>
        public VersionType VersionType { get; set; }

        /// <summary>
        /// 发布类型 正式和测试
        /// </summary>
        public ReleaseType ReleaseType { get; set; }

        /// <summary>
        /// 体验版地址
        /// </summary>
        public string ExpQrUrl { get; set; }

        /// <summary>
        /// 临时版本号
        /// </summary>
        public int TempVersion { get; set; }

    }
}
