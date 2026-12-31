using MongoDB.Bson;
using MongoDB.Bson.Serialization.Attributes;
using Repository.IEntity;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.PayCenter.Entity.TaskModel
{
    /// <summary>
    /// 
    /// </summary>
    [BsonIgnoreExtraElements]
    public class OrderSharingTask : TaskBase, IEntity<String>
    {
        /// <summary>
        /// Key 自动生成
        /// </summary>
        [BsonId]
        [BsonRepresentation(BsonType.ObjectId)]
        public string ID { get; set; }

        /// <summary>
        /// 分账ID
        /// </summary>
        public string SharingOrderId { get; set; }

        /// <summary>
        /// 分账数据
        /// </summary>
        public List<SharingData> SharingData { get; set; }

        /// <summary>
        /// 
        /// </summary>
        /// <returns></returns>
        public override string GetSerchKey()
        {
            return SharingOrderId;
        }
    }
}
