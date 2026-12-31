using MongoDB.Bson.Serialization.Attributes;
using Repository.IEntity;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Custom.Entity.Coupons
{
    [Serializable]
    [BsonIgnoreExtraElements]
    public class CouponNotifyTask<TEntity> : IAutoIncr<long>
    {
        /// <summary>
        ///自增主键
        /// </summary>
        [BsonId]
        public long ID { get; set; }
        /// <summary>
        /// 通知类型 1:发券,2:核销
        /// </summary>
        public byte NotifyType { get; set; }
        public long MallID { get; set; }
        public string MallType { get; set; }
        public long UID { get; set; }
        /// <summary>
        /// 追踪ID【四级渠道ID】
        /// </summary>
        public string TraceID { get; set; }
        public TEntity NotifyData { get; set; }
    }
}
