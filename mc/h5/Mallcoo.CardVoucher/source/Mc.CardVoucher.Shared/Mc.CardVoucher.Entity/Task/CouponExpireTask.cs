using MongoDB.Bson;
using MongoDB.Bson.Serialization.Attributes;
using Repository.IEntity;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.CardVoucher.Entity
{
    /// <summary>
    /// 卡券过期任务表，将到了过期时间的卡券全部过期掉
    /// </summary>
    [BsonIgnoreExtraElements]
    public class CouponExpireTask : IAutoIncr<long>
    {
        /// <summary>
        /// 主键
        /// </summary>
        [BsonId]
        public long ID { get; set; }

        /// <summary>
        /// 商场ID
        /// </summary>
        public long MallID { get; set; }

        /// <summary>
        /// 卡券ID
        /// </summary>
        public long CVIID { get; set; }

        /// <summary>
        /// 发券业务ID
        /// </summary>
        public long PICID { get; set; }

        /// <summary>
        /// 卡券过期时间
        /// </summary>
        [BsonDateTimeOptions(Kind = DateTimeKind.Local)]
        public DateTime OverdueTime { get; set; }

        /// <summary>
        /// 执行次数
        /// </summary>
        public int ExecuteCount { get; set; }

        /// <summary>
        /// 卡券过期时间格式化（格式：yyyyMMdd），用作索引
        /// </summary>
        public int OverdueTimeFormat { get; set; }

        /// <summary>
        /// 描述
        /// </summary>
        public string Desc { get; set; }

        /// <summary>
        /// 创建时间
        /// </summary>
        [BsonDateTimeOptions(Kind = DateTimeKind.Local)]
        public DateTime CreateTime { get; set; }

        /// <summary>
        /// 更新时间
        /// </summary>
        [BsonDateTimeOptions(Kind = DateTimeKind.Local)]
        public DateTime UpdateTime { get; set; }

        /// <summary>
        /// 默认构造函数
        /// </summary>
        public CouponExpireTask()
        {
            this.CreateTime = DateTime.Now;
        }
    }
}
