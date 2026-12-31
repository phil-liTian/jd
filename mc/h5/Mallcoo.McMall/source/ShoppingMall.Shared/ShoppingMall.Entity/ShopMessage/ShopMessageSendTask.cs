using MongoDB.Bson.Serialization.Attributes;
using Repository.IEntity;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShoppingMall.Entity.ShopMessage
{
    [BsonIgnoreExtraElements]
    public class ShopMessageSendTask : IEntity<long>, Repository.IEntity.IAutoIncr<long>
    {
        [BsonId]
        public long ID { get; set; }

        /// <summary>
        /// 商户Id
        /// </summary>
        public long ShopID { get; set; }

        /// <summary>
        /// 商场ID
        /// </summary>
        public long MallID { get; set; }

        /// <summary>
        /// 订单ID
        /// </summary>
        public long OrderId { get; set; }

        /// <summary>
        /// 退款单ID
        /// </summary>
        public long ReturnOrderId { get; set; }

        /// <summary>
        /// 关联ID
        /// </summary>
        public long RefID { get; set; }

        /// <summary>
        /// 消息类型
        /// </summary>
        public MessageType MessageType { get; set; }

        /// <summary>
        /// 记录创建时间
        /// </summary>
        public DateTime CreateTime { get; set; }

        public ShopMessageSendTask()
        {
            MessageType = MessageType.Order;
            CreateTime = DateTime.Now;
        }
    }

    public enum MessageType
    {
        /// <summary>
        /// 下单
        /// </summary>
        Order=1,

        /// <summary>
        /// 退单
        /// </summary>
        ReturnOrder=2,

        /// <summary>
        /// 待发货
        /// </summary>
        WaitSend=3
    }
}
