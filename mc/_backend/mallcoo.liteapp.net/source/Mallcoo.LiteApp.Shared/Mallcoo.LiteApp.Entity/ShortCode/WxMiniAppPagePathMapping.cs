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
    /// 小程序建议地址配置（此功能已经废弃）
    /// </summary>
    [BsonIgnoreExtraElements]
    public class WxMiniAppPagePathMapping : BaseEntity, IAutoIncr<long>
    {
        /// <summary>
        /// 主键ID
        /// </summary>
        [BsonId]
        public long ID { get; set; }

        /// <summary>
        /// 小程序地址
        /// </summary>
        public string PagePath { get; set; }

        /// <summary>
        /// 业务标记
        /// </summary>
        public string BusinessName { get; set; }
    }
}
