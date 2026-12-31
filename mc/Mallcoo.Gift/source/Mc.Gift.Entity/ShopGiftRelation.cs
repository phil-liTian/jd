using MongoDB.Bson;
using MongoDB.Bson.Serialization.Attributes;
using Repository.IEntity;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Gift.Entity
{
    /// <summary>
    /// 商户礼品
    /// </summary>
    [Serializable]
    [BsonIgnoreExtraElements]
    public class ShopGiftRelation : IEntity<string>
    {
        /// <summary>
        /// 商户优惠ID
        /// </summary>
        [BsonId]
        [BsonRepresentation(BsonType.ObjectId)]       
        public string ID { get; set; }

        /// <summary>
        /// 商场ID
        /// </summary>
        public long MallID { get; set; }

        /// <summary>
        /// 优惠ID
        /// </summary>
        public long GiftID { get; set; }

        /// <summary>
        /// 商户ID
        /// </summary>
        public long ShopID { get; set; }

        /// <summary>
        /// 卡券规则ID
        /// </summary>
        public long CVRID { get; set; }

        /// <summary>
        /// 投放ID
        /// </summary>
        public long PICMID { get; set; }
    }
}
