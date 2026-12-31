using MongoDB.Bson.Serialization.Attributes;
using Repository.IEntity;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.PayCenter.Entity.Pay
{
    [BsonIgnoreExtraElements]
    public class AliNoSecPayHistory : IEntity<string>
    {
        /// <summary>
        ///自增主键
        /// </summary>
        [BsonId]
        [BsonRepresentation(MongoDB.Bson.BsonType.ObjectId)]
        public string ID { get; set; }

        public long MallId { get; set; }

        public string OrderId { get; set; }

        public string OrderNo { get; set; }

        public string CarNumber { get; set; }

        public decimal Amount { get; set; }

        public DateTime CreateTime { get; set; }

        public RequestData AgreementQueryRequestData { get; set; }

        public List<RequestData> PayRequestData { get; set; }

        public bool IsSuccessPay { get; set; }

        public AliNoSecPayHistory()
        {
            PayRequestData = new List<RequestData>();
        }
    }

    public class RequestData
    {
        public DateTime OperateTime { get; set; }
        public string RequestInfo { get; set; }
        public string ResponseInfo { get; set; }
        public string ErrorMsg { get; set; }
        public bool IsSuccess { get; set; }
        public double SpendMilliseconds { get; set; }
    }
}
