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
    /// 已支持的插件
    /// </summary>
    [BsonIgnoreExtraElements]
    public class Plugin : BaseEntity, IAutoIncr<long>
    {
        /// <summary>
        /// ID
        /// </summary>
        [BsonId]
        public long ID { get; set; }

        /// <summary>
        /// 插件名称
        /// </summary>
        public string PluginName { get; set; }

        /// <summary>
        /// 插件标记
        /// </summary>
        public string Tag { get; set; }

        /// <summary>
        /// 插件appid
        /// </summary>
        public string PluginAppId { get; set; }

        /// <summary>
        /// 版本号
        /// </summary>
        public string Version { get; set; }

        /// <summary>
        /// 插件appid
        /// </summary>
        public string Export { get; set; }

        /// <summary>
        /// 插件状态
        /// </summary>
        public PluginState PluginState { get; set; }

        /// <summary>
        /// 是否微信内部插件
        /// </summary>
        public bool IsInternal { get; set; }

    }

    /// <summary>
    /// 插件扩展字段
    /// </summary>
    public class PluginExtJsonData
    {
        /// <summary>
        /// 版本
        /// </summary>
        public string version { get; set; }

        /// <summary>
        /// 提供者
        /// </summary>
        public string provider { get; set; }
        /// <summary>
        /// 导出文件
        /// </summary>
        public string export { get; set; }
    }
}
