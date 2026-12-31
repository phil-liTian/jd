using MongoDB.Bson.Serialization.Attributes;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Custom.Entity.ITC
{
    /// <summary>
    /// ITC积分换礼活动、礼品
    /// </summary>
    public class ITCGiftOrActivity : LBaseMPEntity
    {
        /// <summary>
        /// 名称
        /// </summary>
        public string Name { get; set; }
        /// <summary>
        /// 类型（0：活动、1：礼品）
        /// </summary>
        public int Type { get; set; }

        /// <summary>
        /// 活动id集合
        /// </summary>
        [BsonIgnore]
        public List<long> GiftUnionActivity { get; set; }

        public List<giftData> giftstandard { get; set; }
    }
    public class giftData
    {
        public long giftId { get; set; }
        public string giftName { get; set; }
        public int count { get; set; }
    }

    public class ITCGiftUnionActivity : LBaseMPEntity
    {
        /// <summary>
        /// 活动id
        /// </summary>
        public long ActivityId { get; set; }
        /// <summary>
        /// 活动id集合
        /// </summary>
        public List<long> GiftId { get; set; }
    }
}
