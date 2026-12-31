using Mc.Park.Enum;
using MongoDB.Bson;
using MongoDB.Bson.Serialization.Attributes;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Park.Entity
{
    /// <summary>
    /// 日历实体
    /// </summary>
    [BsonIgnoreExtraElements]
    public class Calendar : Repository.IEntity.IEntity<string>
    {
        /// <summary>
        ///主键
        /// </summary>
        [BsonId]
        [BsonRepresentation(BsonType.ObjectId)]
        public string ID { get; set; }

        /// <summary>
        /// 日期
        /// </summary>
        public string DateTime { get; set; }

        /// <summary>
        /// 备注
        /// </summary>
        public string Describe { get; set; }

        /// <summary>
        /// 节日类型
        /// </summary>
        public BonusConvertTimeType DateType { get; set; }

        public Calendar()
        { }
    }
}
