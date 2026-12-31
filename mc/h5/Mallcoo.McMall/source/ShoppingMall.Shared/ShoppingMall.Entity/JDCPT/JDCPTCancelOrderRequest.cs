using Mallcoo.Lib.Enum;
using MongoDB.Bson.Serialization.Attributes;
using Repository.IEntity;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShoppingMall.Entity
{
    /// <summary>
    /// 开普勒订单取消申请
    /// </summary>
    [Serializable]
    [BsonIgnoreExtraElements]
    public class JDCPTCancelOrderRequest : IEntity<string>
    {
        /// <summary>
        /// ID
        /// </summary>
        [BsonRepresentation(MongoDB.Bson.BsonType.ObjectId)]
        [BsonId]
        public string ID { get; set; }

        /// <summary>
        /// 京东订单号
        /// </summary>
        public long CPTOrderId { get; set; }

        /// <summary>
        /// 3 | 申请取消: 一般是C端用户申请取消，发生于未发货前
        /// 4 | 申请拒收: 用户申请拒收，发生于已发货后
        /// </summary>
        public int requestType { get; set; }

        /// <summary>
        /// 渠道订单号，即猫酷订单号
        /// </summary>
        public long ChannelOrderId { get; set; }

        /// <summary>
        /// 猫酷退单ID（当requestType为3时有值）
        /// </summary>
        public long McReturnOrderId { get; set; }

        /// <summary>
        /// 更新时间
        /// </summary>
        [BsonDateTimeOptions(Kind = DateTimeKind.Local)]
        public DateTime UpdateTime { get; set; }

        public JDCPTCancelOrderRequest()
        {
            this.UpdateTime = DateTime.Now;
        }
    }
}
