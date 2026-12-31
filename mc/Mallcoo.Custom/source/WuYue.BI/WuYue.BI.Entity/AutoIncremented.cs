using MongoDB.Bson;
using MongoDB.Bson.Serialization.Attributes;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace WuYue.BI.Entity
{
    /// <summary>
    /// 流水号管理
    /// </summary>
    [BsonIgnoreExtraElements]
    public class AutoIncremented : Repository.IEntity.IEntity<string>
    {
        /// <summary>
        ///主键
        /// </summary>
        [BsonRepresentation(BsonType.ObjectId)]
        [BsonId]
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

        /// <summary>
        /// 
        /// </summary>
        public AutoIncremented()
        {
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="CollectionName">表名</param>
        /// <param name="FieldName">字段名</param>
        /// <param name="IncrementID">自增值</param>
        public AutoIncremented(string CollectionName, string FieldName, long IncrementID)
        {
            this.IncrementID = IncrementID;
            this.CollectionName = CollectionName;
            this.FieldName = FieldName;
        }
    }
}
