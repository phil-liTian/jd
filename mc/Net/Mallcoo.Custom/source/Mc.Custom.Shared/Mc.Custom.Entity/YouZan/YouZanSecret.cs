using MongoDB.Bson.Serialization.Attributes;
using Repository.IEntity;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Custom.Entity.YouZan
{
    [BsonIgnoreExtraElements]
    public class YouZanSecret : IEntity<string>
    {
        /// <summary>
        /// 主键
        /// </summary>
        [BsonRepresentation(MongoDB.Bson.BsonType.ObjectId)]
        [BsonId]
        public string ID { get; set; }
        /// <summary>
        /// 商场ID
        /// </summary>
        public long MallID { get; set; }
        /// <summary>
        /// 有赞云分配的应用client_id
        /// </summary>
        public string Client_id { get; set; }
        /// <summary>
        /// 有赞云分配的应用client_secret
        /// </summary>
        public string Client_secret { get; set; }

        /// <summary>
        /// 商户ID
        /// </summary>
        public string Shop_id { get; set; }
    }
}
