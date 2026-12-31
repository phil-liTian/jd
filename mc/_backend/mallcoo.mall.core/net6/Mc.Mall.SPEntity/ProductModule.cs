using MongoDB.Bson.Serialization.Attributes;
using Repository.IEntity;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Mall.Entity
{
    /// <summary>
    /// 产品模块
    /// </summary>
    [BsonIgnoreExtraElements]
    public class ProductModule : IAutoIncr<long>
    {
        /// <summary>
        ///自增主键
        /// </summary>
        [BsonId]
        public long ID { get; set; }

        /// <summary>
        /// 编号
        /// </summary>
        public string ModuleCode { get; set; }

        /// <summary>
        /// 模块名称
        /// </summary>
        public string ModuleName { get; set; }

        /// <summary>
        ///父级
        /// </summary>
        public long? ParentID { get; set; }

        /// <summary>
        /// 版本名称
        /// </summary>
        public string VersionName { get; set; }
        /// <summary>
        /// 模块URL
        /// </summary>
        public string ModelUrl { get; set; }

        #region 创互小程序插件

        /// <summary>
        /// 小程序插件版本
        /// </summary>
        public string LiteAppPluginVersion { get; set; }

        /// <summary>
        /// 小程序插件AppID
        /// </summary>
        public string LiteAppPluginAppID { get; set; }

        /// <summary>
        /// 小程序插件Url
        /// </summary>
        public string LiteAppPluginUrl { get; set; }
        #endregion

    }
}
