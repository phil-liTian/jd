using Mc.Settlement.Enum;
using MongoDB.Bson.Serialization.Attributes;
using Repository.IEntity;
using System;

namespace Mc.Settlement.Entity
{
    /// <summary>
    /// 信用时长记录
    /// </summary>
    [BsonIgnoreExtraElements]
    public class CreditDurationRecord : IAutoIncr<long>
    {
        /// <summary>
        /// 主键Id
        /// </summary>
        [BsonId]
        public long ID { get; set; }

        /// <summary>
        /// 商场ID
        /// </summary>
        public long MallID { get; set; }

        /// <summary>
        /// 销控产品ID
        /// </summary>
        public long SaleManageProductID { get; set; }

        /// <summary>
        /// 销控产品Code（作为服务商帐号MchNo）（对应资金池业务ID，CashBusinessID）
        /// </summary>
        public string ProdCode { get; set; }

        /// <summary>
        /// 类型
        /// </summary>
        public CreditDurationOperationType Type { get; set; }
        /// <summary>
        /// 信用时长时间戳
        /// </summary>
        public long CreditExpiredTimeStamp { get; set; }

        /// <summary>
        ///记录创建时间
        /// </summary>
        [BsonDateTimeOptions(Kind = DateTimeKind.Local)]
        public DateTime CreateTime { get; set; }

        /// <summary>
        ///信用过期时间
        /// </summary>
        [BsonDateTimeOptions(Kind = DateTimeKind.Local)]
        public DateTime? CreditExpiredTime { get; set; }

        /// <summary>
        /// 初始化
        /// </summary>
        public CreditDurationRecord()
        {
            CreateTime = DateTime.Now;
        }

    }
}
