using Mc.InvoiceCenter.Enum;
using MongoDB.Bson.Serialization.Attributes;
using Repository.IEntity;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.InvoiceCenter.Entity
{
    /// <summary>
    /// 订单日志
    /// </summary>
    [BsonIgnoreExtraElements]
    public class InvoiceOrderLog : IAutoIncr<long>
    {
        /// <summary>
        /// 自增主键
        /// </summary>
        [BsonId]
        public long ID { get; set; }

        /// <summary>
        /// 订单ID
        /// </summary>
        public long OrderID { get; set; }

        /// <summary>
        /// 订单编号
        /// </summary>
        public string OrderNo { get; set; }

        /// <summary>
        /// 订单创建时间
        /// </summary>
        [BsonDateTimeOptions(Kind = DateTimeKind.Local)]
        public DateTime OrderTime { get; set; }

        /// <summary>
        /// 订单日志事件
        /// </summary>
        public OrderLogEvent LogEvent { get; set; }

        /// <summary>
        /// 第三方接口日志
        /// </summary>
        public string InterfaceLog { get; set; }

        /// <summary>
        /// 备注
        /// </summary>
        public string LogMsg { get; set; }

        /// <summary>
        /// 日志记录时间
        /// </summary>
        [BsonDateTimeOptions(Kind = DateTimeKind.Local)]
        public DateTime LogTime { get; set; }

        /// <summary>
        /// 操作方
        /// </summary>
        public string Operator { get; set; }
    }
}
