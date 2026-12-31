using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using MongoDB.Bson;
using MongoDB.Bson.Serialization.Attributes;
using Repository.IEntity;
using Mc.Gift.Enum;

namespace Mc.Gift.Entity
{
    /// <summary>
    /// 兑换记录日志(已废弃)
    /// </summary>
    [BsonIgnoreExtraElements]
    public class GiftExchangeRecordLog: IEntity<string>
    {
        [BsonId]
        [BsonRepresentation(BsonType.ObjectId)]
        public string ID { get; set; }

        /// <summary>
        /// 商场ID
        /// </summary>
        public long MallID { get; set; }

        /// <summary>
        /// 礼品ID
        /// </summary>
        public long GiftID { get; set; }

        /// <summary>
        /// 礼品名称
        /// </summary>
        public string GiftName { get; set; }

        /// <summary>
        /// 用户ID
        /// </summary>
        public long UID { get; set; }

        /// <summary>
        /// 兑礼单编号
        /// </summary>
        public string OrderNo { get; set; }

        /// <summary>
        /// 兑礼记录ID
        /// </summary>
        public long RecordID { get; set; }

        /// <summary>
        /// 兑礼记录状态
        /// </summary>
        public List<OperationItem> OperationItems { get; set; }

        /// <summary>
        /// 日志记录时间
        /// </summary>
        [BsonDateTimeOptions(Kind =DateTimeKind.Local)]
        public DateTime CreateTime { get; set; }

        /// <summary>
        /// 是否已发券
        /// </summary>
        public bool IsSendCoupon { get; set; } = false;
    }

    /// <summary>
    /// 操作记录
    /// </summary>
    public class OperationItem
    {
        /// <summary>
        /// 兑礼记录状态
        /// </summary>
        public RecordStatus RecordStatus { get; set; } = RecordStatus.Created;

        /// <summary>
        /// 操作日志
        /// </summary>
        public string OperationDesc { get; set; }

        /// <summary>
        /// 日志记录时间
        /// </summary>
        [BsonDateTimeOptions(Kind = DateTimeKind.Local)]
        public DateTime UpdateTime { get; set; }
    }


}
