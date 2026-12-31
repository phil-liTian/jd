using Mc.MemberPro.Enum;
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
    /// 券回滚任务表
    /// </summary>
    [BsonIgnoreExtraElements]
    public class CouponRollbackTask : IEntity<string>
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
        /// 用户ID
        /// </summary>
        public long UserID { get; set; }

        /// <summary>
        /// 订单号（Order.OrderNo）
        /// </summary>
        public string OrderNo { get; set; }

        /// <summary>
        /// 次数
        /// </summary>
        public int Timce { get; set; }

        /// <summary>
        /// 任务状态
        /// </summary>
        public Status Status { get; set; }

        /// <summary>
        /// 任务创建时间
        /// </summary>
        [BsonDateTimeOptions(Kind = DateTimeKind.Local)]
        public DateTime CreateTime { get; set; }

        /// <summary>
        /// 错误信息
        /// </summary>
        public string Msg { get; set; }

        public CouponRollbackTask()
        {
            CreateTime = DateTime.Now;
            Status = Status.Normal;
        }
    }
}
