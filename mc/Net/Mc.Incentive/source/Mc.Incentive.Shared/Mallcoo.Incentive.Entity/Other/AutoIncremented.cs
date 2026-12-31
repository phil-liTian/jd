using MongoDB.Bson;
using MongoDB.Bson.Serialization.Attributes;
using Repository.IEntity;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Incentive.Entity.Other
{
    /// <summary>
    /// 流水号管理
    /// </summary>
    [BsonIgnoreExtraElements]
    public class AutoIncremented : IAutoIncr<string>
    {
        /// <summary>
        ///主键
        /// </summary>
        [BsonId]
        [BsonRepresentation(BsonType.ObjectId)]
        public string ID { get; set; }

        /// <summary>
        /// 表名
        /// </summary>
        public string CollectionName { get; set; }

        /// <summary>
        /// 字段名
        /// </summary>
        public string FieldName { get; set; }

        /// <summary>
        /// 值
        /// </summary>
        public long IncrementID { get; set; }

        /// <summary>
        /// 商户id
        /// </summary>
        public long ShopID { get; set; }

        /// <summary>
        /// 商场id
        /// </summary>
        public long MallID { get; set; }
    }
}
