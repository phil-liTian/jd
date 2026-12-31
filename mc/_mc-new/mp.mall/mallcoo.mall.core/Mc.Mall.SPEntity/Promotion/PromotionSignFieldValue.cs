using Mc.Mall.Enum;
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
    /// 报名字段值
    /// </summary>
    [BsonIgnoreExtraElements]
    public class PromotionSignFieldValue : IAutoIncr<long>
    {
        /// <summary>
        /// 编号
        /// </summary>
        [BsonId]
        public long ID { get; set; }

        /// <summary>
        /// 字段英文名称
        /// </summary>
        public string Name { get; set; }

        public PromotionSignFieldType PromotionSignFieldType { get; set; }

        /// <summary>
        /// 中文说明
        /// </summary>
        public string Desc { get; set; }

        /// <summary>
        /// 字段值ID(下拉列表或多项ID)
        /// </summary>
        public string Key { get; set; }

        /// <summary>
        /// 字段值
        /// </summary>
        public string Value { get; set; }

    }
}
