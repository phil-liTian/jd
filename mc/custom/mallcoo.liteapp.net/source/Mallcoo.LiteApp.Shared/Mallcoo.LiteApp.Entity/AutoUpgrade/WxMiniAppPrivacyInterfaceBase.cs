using MongoDB.Bson.Serialization.Attributes;
using Repository.IEntity;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mallcoo.LiteApp.Entity.AutoUpgrade
{
    /// <summary>
    /// 基础数据维护
    /// </summary>
    public class WxMiniAppPrivacyInterfaceBase : IAutoIncr<long>
    {
        /// <summary>
        /// 主键ID
        /// </summary>
        [BsonId]
        public long ID { get; set; }

        /// <summary>
        /// 协议内容
        /// </summary>
        public List<PrivacyInterfaceData> PrivacyInterfaceData { get; set; }

        /// <summary>
        /// 是否启用
        /// </summary>
        public bool Enable { get; set; }

        /// <summary>
        /// 
        /// </summary>
        public int Version { get; set; }

    }

    /// <summary>
    /// 隐私协议内容
    /// </summary>
    public class PrivacyInterfaceData
    {
        /// <summary>
        /// 
        /// </summary>
        public int Sort { get; set; }
    }
}
