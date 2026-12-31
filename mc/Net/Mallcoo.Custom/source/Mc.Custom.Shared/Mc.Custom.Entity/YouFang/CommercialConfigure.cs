using MongoDB.Bson.Serialization.Attributes;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Custom.Entity.YouFang
{
    /// <summary>
    /// 业态配置
    /// </summary>
    [BsonIgnoreExtraElements]
    public class CommercialConfigure
    {
        /// <summary>
        /// 业态ID
        /// </summary>
        public long ID { get; set; }
        /// <summary>
        /// 业态名称
        /// </summary>
        public string Title { get; set; }
    }
}
