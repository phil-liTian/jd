using MongoDB.Bson.Serialization.Attributes;
using Repository.IEntity;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Mall.Entity.Picks
{
    /// <summary>
    /// 已更改到新版页面管理的商场
    /// </summary>
    [BsonIgnoreExtraElements]
    public class PageNewEditionMall : IAutoIncr<long>
    {
        /// <summary>
        /// ID主键
        /// </summary>
        [BsonId]
        public long ID { get; set; }

        /// <summary>
        /// 所属商场ID
        /// </summary>
        public long MallID { get; set; }
    }
}
