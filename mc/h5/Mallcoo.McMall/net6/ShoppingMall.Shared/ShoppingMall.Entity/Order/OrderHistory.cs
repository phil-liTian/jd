using MongoDB.Bson;
using MongoDB.Bson.Serialization.Attributes;
using ShoppingMall.Enum;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShoppingMall.Entity
{
    [BsonIgnoreExtraElements]
    public class OrderHistory : Repository.IEntity.IEntity<string>
    {
        /// <summary>
        /// 编号
        /// </summary>
        [BsonRepresentation(BsonType.ObjectId)]
        [BsonId]
        public string ID { get; set; }

        /// <summary>
        /// 订单ID
        /// </summary>
        public long OrderID { get; set; }

        /// <summary>
        /// 日志内容
        /// </summary>
        public string OrderLogContent { get; set; }

        /// <summary>
        /// 操作类型
        /// </summary>
        public OrderOperateType OrderOperateType { get; set; }

        /// <summary>
        /// 原始订单
        /// </summary>
        public Order OldOrder { get; set; }

        /// <summary>
        /// 原始订单详情
        /// </summary>
        public List<OrderDetail> OldOrderDetailList { get; set; }

        /// <summary>
        /// 订单
        /// </summary>
        public Order NewOrder { get; set; }

        /// <summary>
        /// 订单详情
        /// </summary>
        public List<OrderDetail> NewOrderDetailList { get; set; }

        /// <summary>
        /// 记录创建人ID
        /// </summary>
        public long CreatorID { get; set; }

        /// <summary>
        /// 创建人
        /// </summary>
        public string Creator { get; set; }

        /// <summary>
        /// 创建时间
        /// </summary>
        [BsonDateTimeOptions(Kind = DateTimeKind.Local)]
        public DateTime CreateTime { get; set; }

        /// <summary>
        /// 订单历史
        /// </summary>
        public OrderHistory()
        {
            CreateTime = DateTime.Now;

            OldOrderDetailList = new List<OrderDetail>();
            NewOrderDetailList = new List<OrderDetail>();
        }
    }
}
