using System;
using Mc.PayCenter.Enum;
using MongoDB.Bson.Serialization.Attributes;
using Repository.IEntity;

namespace Mc.PayCenter.Entity.Test
{
    [BsonIgnoreExtraElements]
    public class RefundOrder:IEntity<String>
    {
        /// <summary>
        /// Key 
        /// </summary>
        [BsonId]
        public string ID { get; set; }

        public string OrderNo { get; set; }
        public string RefundDes { get; set; }
        public RefundState State { get; set; }
        public decimal RefundAmount { get; set; }

        [BsonDateTimeOptions(Kind = DateTimeKind.Local)]
        public DateTime CreateTime { get; set; }
        [BsonDateTimeOptions(Kind = DateTimeKind.Local)]
        public DateTime RefundDate { get; set; }
        public string ErrCode { get; set; }
        public string ErrMsg { get; set; }
        public ManualRefundState ManualState { get; set; }
        public string ManualReson { get; set; }
        public DateTime ProcessTime { get; set; }
        public string ManualRemark { get; set; }

    }
}
