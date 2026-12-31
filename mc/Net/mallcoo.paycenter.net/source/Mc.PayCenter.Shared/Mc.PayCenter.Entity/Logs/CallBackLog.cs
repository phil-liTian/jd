using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using MongoDB.Bson;
using MongoDB.Bson.Serialization.Attributes;
using Repository.IEntity;

namespace Mc.PayCenter.Entity.Logs
{
    [BsonIgnoreExtraElements]
    public class CallBackLog:IEntity<String>
    {
        [BsonId]
        [BsonRepresentation(BsonType.ObjectId)]
        public string ID { get; set; }
        /// <summary>
        /// 支付单号
        /// </summary>
        public string OrderNo { get; set; }
        /// <summary>
        /// 通知信息
        /// </summary>
        public string Notify { get; set; }
        /// <summary>
        /// 记录时间
        /// </summary>
        [BsonDateTimeOptions(Kind = DateTimeKind.Local)]
        public DateTime CreateTime { get; set; }
        /// <summary>
        /// 日志内容
        /// </summary>
        public string LogString { get; set; }
        /// <summary>
        /// 支付渠道 
        /// </summary>
        public string Channel { get; set; }

        public CallBackLog()
        {
            CreateTime = DateTime.Now;
        }
    }
}
