using MongoDB.Bson.Serialization.Attributes;
using Repository.IEntity;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.MemberPro.Entity
{
    /// <summary>
    /// 流水号管理
    /// </summary>
    [BsonIgnoreExtraElements]
    public class AutoIncremented : IEntity<string>
    {
        /// <summary>
        /// ID
        /// </summary>
        [BsonRepresentation(MongoDB.Bson.BsonType.ObjectId)]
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
        /// 商场id
        /// </summary>
        public long MallID { get; set; }

        /// <summary>
        /// 商户id
        /// </summary>
        public long ShopID { get; set; }

        public AutoIncremented()
        {

        }

        public AutoIncremented(string collectionName, string fieldName, long incrementID)
        {
            CollectionName = collectionName;
            FieldName = fieldName;
            IncrementID = incrementID;
        }

        public AutoIncremented(string collectionName, string fieldName, long incrementID, long mallID, long shopID)
        {
            CollectionName = collectionName;
            FieldName = fieldName;
            IncrementID = incrementID;
            MallID = mallID;
            ShopID = shopID;
        }
    }
}
