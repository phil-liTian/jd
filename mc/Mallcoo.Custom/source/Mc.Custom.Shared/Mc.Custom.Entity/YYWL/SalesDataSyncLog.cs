using Mc.Custom.Enum;
using Mc.Custom.Enum.LD;
using MongoDB.Bson.Serialization.Attributes;
using Repository.IEntity;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Custom.Entity.YYWL
{
    /// <summary>
    /// 销售数据同步日志
    /// </summary>
    [Serializable]
    [BsonIgnoreExtraElements]
    public class SalesDataSyncLog : IAutoIncr<long>
    {
        /// <summary>
        ///自增主键
        /// </summary>
        [BsonId]
        public long ID { get; set; }

        /// <summary>
        /// 商场
        /// </summary>
        public long MallID { get; set; }

        /// <summary>
        /// 商户ID
        /// </summary>
        public long ShopID { get; set; } = 0;

        /// <summary>
        /// 同步成功/失败
        /// </summary>
        public bool SyncResult { get; set; }

        /// <summary>
        /// 同步时间
        /// </summary>
        [BsonDateTimeOptions(Kind = DateTimeKind.Local)]
        public DateTime SyncTime { get; set; }

        /// <summary>
        /// 订单号
        /// </summary>
        public long OrderID { get; set; }

        /// <summary>
        /// 订单号
        /// </summary>
        public string OrderNo { get; set; }

        /// <summary>
        /// 交易时间
        /// </summary>
        [BsonDateTimeOptions(Kind = DateTimeKind.Local)]
        public DateTime? TradeTime { get; set; }

        /// <summary>
        /// 同步失败原因
        /// </summary>
        public string ErrLog { get; set; }
    }
}
