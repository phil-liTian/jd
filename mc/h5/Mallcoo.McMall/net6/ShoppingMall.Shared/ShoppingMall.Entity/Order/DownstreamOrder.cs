using Mc.Mall.Enum;
using MongoDB.Bson.Serialization.Attributes;
using ShoppingMall.Enum;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShoppingMall.Entity
{
    /// <summary>
    /// 下游分销商 订单号绑定关系
    /// </summary>
    [BsonIgnoreExtraElements]
    public class DownstreamOrder : BaseEntity, Repository.IEntity.IAutoIncr<long>
    {

        /// <summary>
        /// 编号
        /// </summary>
        [BsonId]
        public long ID { get; set; }

        /// <summary>
        /// 商场ID
        /// </summary>
        public long MallID { get; set; }

        /// <summary>
        /// 交易单号
        /// </summary>
        public long OrderTradeID { get; set; }


        /// <summary>
        ///  用于标记商品是猫酷商品，还是第三方商品
        /// </summary>
        public ProductSource3TP ProductSource3TP { get; set; }

        /// <summary>
        /// 订单ID
        /// </summary>
        public long OrderID { get; set; }


        /// <summary>
        /// 下游 第三方订单号
        /// </summary>
        public string ThirdOrderID { get; set; }

        /// <summary>
        /// 状态
        /// </summary>
        public Status Status { get; set; }

        public DownstreamOrder()
        {
            Status = Status.Normal;
        }

        public DownstreamOrder(long mallID, long orderTradeID, long orderID, string thirdOrderID, ProductSource3TP productSource3TP)
            :this()
        {
            MallID = mallID;
            OrderTradeID = orderTradeID;
            OrderID = orderID;
            ThirdOrderID = thirdOrderID;
            ProductSource3TP = productSource3TP;
        }
    }
}
