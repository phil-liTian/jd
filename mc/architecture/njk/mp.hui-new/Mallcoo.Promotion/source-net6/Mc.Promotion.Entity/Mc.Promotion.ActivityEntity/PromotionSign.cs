using MongoDB.Bson.Serialization.Attributes;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Promotion.ActivityEntity
{
    [Serializable]
    [BsonIgnoreExtraElements]
    public class PromotionSign : Mc.Mall.Entity.PromotionSign
    {
        /// <summary>
        /// 卡等级ID
        /// </summary>
        public long CardTypeId { get; set; } = 0;

        /// <summary>
        /// 卡等级ID
        /// </summary>
        public string CardTypeName { get; set; }
        /// <summary>
        /// 场次名称
        /// </summary>
        public string SessionName { get; set; }
    }
}
