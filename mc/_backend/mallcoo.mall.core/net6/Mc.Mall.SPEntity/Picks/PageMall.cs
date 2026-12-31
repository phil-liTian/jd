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
    /// 页面管理 需要appid配置得商场记录
    /// </summary>
    [BsonIgnoreExtraElements]
    public class PageMall : IAutoIncr<long>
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
