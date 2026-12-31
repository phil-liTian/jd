using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Mc.PayCenter.Enum;
using MongoDB.Bson;
using MongoDB.Bson.Serialization.Attributes;
using Repository.IEntity;

namespace Mc.PayCenter.Entity
{
    [BsonIgnoreExtraElements]
    public class PayErrorLog:IEntity<string>
    {
        [BsonId]
        [BsonRepresentation(BsonType.ObjectId)]
        public string ID { get; set; }
        public string PayOrderId { get; set; }
        public int Channel { get; set; }
        public long UserId { get; set; }
        public long MallId { get; set; }
        public DateTime LogTime { get; set; }
        public string Reson { get; set; }
        public string OrderNo { get; set; }

        public static PayErrorLog FromOrder(PaymentOrder order,int channel,string orderno,string reason)
        {
            return new PayErrorLog
            {
                PayOrderId = order.Id,
                Channel = channel,
                OrderNo = string.IsNullOrEmpty(orderno)?order.OrderNo:orderno,
                MallId = order.MallId,
                UserId = order.UserId,
                LogTime = DateTime.Now,
                Reson = reason
            };
        }
    }
}
