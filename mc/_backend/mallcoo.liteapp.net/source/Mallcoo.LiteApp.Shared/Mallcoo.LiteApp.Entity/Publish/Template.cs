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
    /// 小程序模板
    /// </summary>
    [BsonIgnoreExtraElements]
    public class Template : BaseEntity, IAutoIncr<long>
    {
        /// <summary>
        /// 模板ID
        /// </summary>
        [BsonId]
        public long ID { get; set; }

        /// <summary>
        /// 版本号
        /// </summary>
        public string Version { get; set; }

        /// <summary>
        /// 模板描述
        /// </summary>
        public string Desc { get; set; }

        /// <summary>
        /// 配置ID
        /// </summary>
        public long ConfigID { get; set; }

        /// <summary>
        /// 模板的状态
        /// </summary>
        public State State { get; set; }

        /// <summary>
        /// 开放平台模板ID
        /// </summary>
        public long OP_TemplateID { get; set; }

        /// <summary>
        /// 是否稳定版本
        /// </summary>
        public bool? IsStabiity { get; set; }

        /// <summary>
        /// 版本介绍
        /// </summary>
        public string Introduce { get; set; }

        /// <summary>
        /// 小程序类型
        /// </summary>
        public MiniAppType MiniAppType { get; set; }

        /// <summary>
        /// 版本类型，定制版，标准版
        /// </summary>
        public VersionType VersionType { get; set; }
        /// <summary>
        /// 是否体验版
        /// </summary>
        public bool IsTrial { get; set; } = false;
    }
}
