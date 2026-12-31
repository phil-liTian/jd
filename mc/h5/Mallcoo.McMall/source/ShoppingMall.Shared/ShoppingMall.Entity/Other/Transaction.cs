using Mallcoo.Lib.Enum;
using MongoDB.Bson.Serialization.Attributes;
using ShoppingMall.Enum;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShoppingMall.Entity.Other
{
    /// <summary>
    /// 事务控制表
    /// 防止用户因为网络等原因重复提交某条数据
    /// </summary>
    [BsonIgnoreExtraElements]
    public class Transaction : Repository.IEntity.IAutoIncr<long>
    {
        [BsonId]
        public long ID { get; set; }

        /// <summary>
        /// 事务唯一标识
        /// </summary>
        public string TrakingID { get; set; }

        /// <summary>
        /// 控制类别
        /// </summary>
        public TransactionType TransactionType { get; set; }

        /// <summary>
        /// 关联ID
        /// </summary>
        public long RID { get; set; }

        /// <summary>
        ///状态
        /// </summary>
        public Status Status { get; set; }

        /// <summary>
        /// 创建时间
        /// </summary>
        [BsonDateTimeOptions(Kind = DateTimeKind.Local)]
        public DateTime CreateTime { get; set; }

        /// <summary>
        /// 
        /// </summary>
        public Transaction() {
            CreateTime = DateTime.Now;
            Status = Status.Normal;
        }
    }
}
