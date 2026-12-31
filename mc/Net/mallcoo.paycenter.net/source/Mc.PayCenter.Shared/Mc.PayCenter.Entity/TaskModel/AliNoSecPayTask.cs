using System;
using System.Collections.Generic;
using Mc.PayCenter.Enum;
using MongoDB.Bson;
using MongoDB.Bson.Serialization.Attributes;
using Repository.IEntity;

namespace Mc.PayCenter.Entity.TaskModel
{
    [BsonIgnoreExtraElements]
    public class AliNoSecPayTask : TaskBase, IEntity<String>
    {
        /// <summary>
        /// Key 自动生成
        /// </summary>
        [BsonId]
        [BsonRepresentation(BsonType.ObjectId)]
        public string ID { get; set; }

        public long MallId { get; set; }

        public string OrderId { get; set; }

        public string OrderNo { get; set; }

        public string CarNumber { get; set; }

        public decimal Amount { get; set; }

        public string OrderAccountId { get; set; }

        public int OrderChannel { get; set; }
        
        public string OrderAppId { get; set; }

        public string OrderReturnUrl { get; set; }

        public string OutParkingId { get; set; }

        public string ParkingId { get; set; }

        /// <summary>
        /// 重试次数
        /// </summary>
        public int RetryCount { get; set; }

        /// <summary>
        /// 下次执行时间
        /// </summary>
        [BsonDateTimeOptions(Kind = DateTimeKind.Local)]
        public DateTime NextExeTime { get; set; }

        public int Interval { get; set; }
       
        public override string GetSerchKey()
        {
            return OrderNo;
        }
    }
}
