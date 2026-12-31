using Mc.Park.Enum;
using MongoDB.Bson.Serialization.Attributes;
using Repository.IEntity;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Park.Entity
{
    /// <summary>
    /// 车牌相关使用记录
    /// </summary>
    [Serializable]
    [BsonIgnoreExtraElements]
    public class DiscountUseLog : IEntity<string>
    {
        /// <summary>
        /// ID
        /// </summary>
        [BsonId]
        [BsonRepresentation(MongoDB.Bson.BsonType.ObjectId)]
        public string ID { get; set; }

        /// <summary>
        /// 商场ID
        /// </summary>
        public long MallID { get; set; }

        /// <summary>
        ///车场ID
        /// </summary>
        public long ParkID { get; set; }

        /// <summary>
        /// 车牌
        /// </summary>
        public string PlateNo { get; set; }

        /// <summary>
        /// 类型
        /// </summary>
        public string Type { get; set; }

        /// <summary>
        /// 抵扣时长
        /// </summary>
        public int Minutes { get; set; }

        /// <summary>
        /// 抵扣金额
        /// </summary>
        public int Amount { get; set; }

        /// <summary>
        /// 创建时间
        /// </summary>
        [BsonDateTimeOptions(Kind = DateTimeKind.Local)]
        public DateTime CreateTime { get; set; }

        ///// <summary>
        ///// 更新时间
        ///// </summary>
        public DateTime UpdateTime { get; set; }

        public DiscountUseLog()
        {
            CreateTime = DateTime.Now;
        }
    }
}
