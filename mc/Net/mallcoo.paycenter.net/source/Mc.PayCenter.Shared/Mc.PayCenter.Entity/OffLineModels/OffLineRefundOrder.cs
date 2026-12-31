using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using MongoDB.Bson;
using MongoDB.Bson.Serialization.Attributes;
using Repository.IEntity;

namespace Mc.PayCenter.Entity.OffLineModels
{
    [BsonIgnoreExtraElements]
    public class OffLineRefundOrder : IEntity<String>
    {
        [BsonId]
        public string ID { get; set; }
        public string OrderId { get; set; }
        public string OutRefundId { get; set; }
        public int RefundAmount { get; set; }
        [BsonDateTimeOptions(Kind = DateTimeKind.Local)]
        public DateTime CreateTime { get; set; }
        public string ReturnId { get; set; }
        public string PosId { get; set; }
        public string CashierId { get; set; }
        public string DevelopShopId { get; set; }
        /// <summary>
        /// 退款方式 （1.原路 2.现金）
        /// </summary>
        public int ReturnMethod { get; set; }
        /// <summary>
        /// 退款状态（1.待退款 2.已退款 3.已取消）
        /// </summary>
        public int Status { get; set; }
        public long MallId { get; set; }
}
}
