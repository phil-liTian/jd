using Mc.CardVoucher.Enum;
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
    /// 卡券 状态变更通知任务
    /// </summary>
    [BsonIgnoreExtraElements]
    public class CouponUseStateNotifyTask : IEntity<string>
    {
        /// <summary>
        /// 主键
        /// </summary>
        [BsonId]
        [BsonRepresentation(BsonType.ObjectId)]
        public string ID { get; set; }

        /// <summary>
        /// 商场ID
        /// </summary>
        public long MallID { get; set; }

        /// <summary>
        /// 券ID
        /// </summary>
        public long CVIID { get; set; }

        /// <summary>
        /// 变更类型
        /// </summary>
        public CouponChangeType ChangeType { get; set; }

        /// <summary>
        /// 业务渠道（目前仅券发放有值）
        /// </summary>
        public CouponChangeChannelV2 ChangeChannel { get; set; }

        /// <summary>
        /// 是否已压入队列（true：已压入，false：待压入）
        /// </summary>
        public bool IsPressIn { get; set; }

        /// <summary>
        /// 是否已锁定（true：锁定，false：未锁定）
        /// 注：任务执行时，会将此列置为true
        /// </summary>
        public bool IsLock { get; set; }

        /// <summary>
        /// 锁定时间
        /// </summary>
        [BsonDateTimeOptions(Kind = DateTimeKind.Local)]
        public DateTime LockTime { get; set; }

        /// <summary>
        /// 任务创建时间
        /// </summary>
        [BsonDateTimeOptions(Kind = DateTimeKind.Local)]
        public DateTime CreateTime { get; set; }

        /// <summary>
        /// 构造函数
        /// </summary>
        public CouponUseStateNotifyTask()
        {
            IsPressIn = false;
            IsLock = false;
            CreateTime = DateTime.Now;
        }
    }
}
