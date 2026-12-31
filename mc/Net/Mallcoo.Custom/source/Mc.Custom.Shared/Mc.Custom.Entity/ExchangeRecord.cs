using MongoDB.Bson.Serialization.Attributes;
using Repository.IEntity;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Custom.Entity
{
    //[Serializable]
    [BsonIgnoreExtraElements]
    /// <summary>
    /// 兑换记录
    /// </summary>
    public class ExchangeRecord : IEntity<string>
    {
        /// <summary>
        /// ID
        /// </summary>
        [BsonRepresentation(MongoDB.Bson.BsonType.ObjectId)]
        [BsonId]
        public string ID { get; set; }

        /// <summary>
        /// 商场ID
        /// </summary>
        public long MallID { get; set; }

        /// <summary>
        /// 用户id
        /// </summary>
        public long UID { get; set; }

        /// <summary>
        /// 会员id
        /// </summary>
        public string CardID { get; set; }

        /// <summary>
        /// 会员卡号
        /// </summary>
        public string CardNo { get; set; }

        /// <summary>
        /// 手机号
        /// </summary>
        public string Mobile { get; set; }

        /// <summary>
        /// 兑换时间
        /// </summary>
        [BsonDateTimeOptions(Kind = DateTimeKind.Local)]
        public DateTime ExchangeTime { get; set; }

        /// <summary>
        /// 使用积分
        /// </summary>
        public double UsedPoint { get; set; }

        /// <summary>
        /// 礼金类型
        /// </summary>
        public string GiftType { get; set; }

        /// <summary>
        /// 礼金金额
        /// </summary>
        public double Cash { get; set; }

        /// <summary>
        /// 兑换是否成功
        /// </summary>
        public bool IsSuccess { get; set; }

        /// <summary>
        /// 有效时间
        /// </summary>
        [BsonDateTimeOptions(Kind = DateTimeKind.Local)]
        public DateTime? EffectivityTime { get; set; }

        /// <summary>
        /// 成功失败信息
        /// </summary>
        public string Message { get; set; }
        
        public ExchangeRecord()
        {
            
        }
    }
}
