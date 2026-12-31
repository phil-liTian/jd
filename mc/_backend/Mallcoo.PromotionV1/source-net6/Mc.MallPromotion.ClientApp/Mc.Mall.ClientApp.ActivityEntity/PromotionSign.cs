using MongoDB.Bson.Serialization.Attributes;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Mall.ClientApp.ActivityEntity
{
    [Serializable]
    [BsonIgnoreExtraElements]
    public class PromotionSign :Mc.Mall.Entity.PromotionSign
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
        /// <summary>
        /// 场次日期--2025-12-23 存储为20251223
        /// </summary>
        public int SessionDay { get; set; }
    }
}
