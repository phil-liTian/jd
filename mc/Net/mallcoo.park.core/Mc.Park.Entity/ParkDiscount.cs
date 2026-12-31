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
    /// 用户用于付停车费的优惠列表
    /// </summary>
    [BsonIgnoreExtraElements]
    public class ParkDiscount : IEntity<string>
    {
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
        public long PID { get; set; }

        /// <summary>
        /// UID 用户ID
        /// </summary>
        public long UID { get; set; }

        /// <summary>
        /// 会员手机号
        /// </summary>
        public string Mobile { get; set; }

        /// <summary>
        /// 优惠分钟数
        /// </summary>
        public decimal DiscountMinutes { get; set; }

        /// <summary>
        /// 优惠总金额数，单位为分
        /// </summary>
        public decimal DiscountAmount { get; set; }
        
        /// <summary>
        /// 创建时间
        /// </summary>
        public DateTime CreateTime { get; set; }

        public ParkDiscount()
        {
            DiscountAmount = 0;
            DiscountMinutes = 0;
            MallID = 0;
            UID = 0;
            CreateTime = DateTime.Now;
            Mobile = "";
            PID = 0;
        }
    }
}
