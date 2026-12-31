using MongoDB.Bson.Serialization.Attributes;
using Repository.IEntity;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShoppingMall.Entity
{
    /// <summary>
    /// 京东全球购库存校验任务
    /// </summary>
    [BsonIgnoreExtraElements]
    public class JDWorldwideStockVerifyTask : IEntity<string>
    {
        /// <summary>
        /// ID
        /// </summary>
        [BsonRepresentation(MongoDB.Bson.BsonType.ObjectId)]
        [BsonId]
        public string ID { get; set; }

        /// <summary>
        /// 规格ID
        /// </summary>
        public long SpecID { get; set; }

        /// <summary>
        /// 对应到开普勒规格ID
        /// </summary>
        public string SpecCode { get; set; }

        /// <summary>
        /// 最后修改时间
        /// </summary>
        [BsonDateTimeOptions(Kind = DateTimeKind.Local)]
        public DateTime UpdateTime { get; set; }

        /// <summary>
        /// 构造函数
        /// </summary>
        public JDWorldwideStockVerifyTask()
        {
            this.UpdateTime = DateTime.Now;
        }
    }
}
