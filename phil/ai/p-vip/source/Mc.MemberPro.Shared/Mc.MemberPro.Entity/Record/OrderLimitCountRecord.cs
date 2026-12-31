using MongoDB.Bson.Serialization.Attributes;
using Repository.IEntity;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.MemberPro.Entity
{
    /// <summary>
    /// 订单领取限制数量变更记录表（用于关闭订单时，重置其对应的领取数量）
    /// </summary>
    [BsonIgnoreExtraElements]
    public class OrderLimitCountRecord : IEntity<long>
    {
        /// <summary>
        /// 主键（Order.ID）
        /// </summary>
        [BsonId]
        public long ID { get; set; }

        /// <summary>
        /// 对应限购总数量记录ID（SumSaleLimitsRecord.ID）（如果有值，则表示需要回滚，否则不需要）
        /// </summary>
        public long SSLCRID { get; set; }

        /// <summary>        
        /// 创建时间        
        /// </summary>        
        [BsonDateTimeOptions(Kind = DateTimeKind.Local)]
        public DateTime CreateTime { get; set; }
    }
}
