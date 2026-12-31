using MongoDB.Bson;
using MongoDB.Bson.Serialization.Attributes;
using Repository.IEntity;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.ClientUser.Entity
{
    /// <summary>
    /// 自增管理表
    /// </summary>
    [BsonIgnoreExtraElements]
    public class AutoIncremented : IEntity<string>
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
        public string CollectionName;

        /// <summary>
        /// 字段名
        /// </summary>
        public string FieldName;

        /// <summary>
        /// 值
        /// </summary>
        public long IncrementID;

        /// <summary>
        /// 商户id，区分会员卡卡号
        /// </summary>
        public long ShopID;

        /// <summary>
        /// 商场id，区分商场会员卡卡号
        /// </summary>
        public long MallID;
        /// <summary>
        /// 集团商场ID
        /// </summary>
        public long ProjectType { get; set; }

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
