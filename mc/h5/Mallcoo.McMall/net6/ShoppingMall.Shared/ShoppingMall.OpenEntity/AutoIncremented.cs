using MongoDB.Bson;
using MongoDB.Bson.Serialization.Attributes;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShoppingMall.OpenEntity
{
    /// <summary>
    /// 自增管理表
    /// </summary>
    [Serializable]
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
        /// 关联值
        /// </summary>
        public string RelationValue { get; set; }

        /// <summary>
        /// 值
        /// </summary>
        public long IncrementID { get; set; }

        /// <summary>
        /// 商户id，区分会员卡卡号
        /// </summary>
        public long? ShopID { get; set; }

        /// <summary>
        /// 商场id，区分商场会员卡卡号
        /// </summary>
        public long? MallID { get; set; }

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
            this.ShopID = 0;
            this.MallID = 0;
        }
    }
}
