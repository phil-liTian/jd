using MongoDB.Bson.Serialization.Attributes;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShoppingMall.Entity
{
    /// <summary>
    /// 退换货
    /// </summary>
    [BsonIgnoreExtraElements] 
    public class Refund : Repository.IEntity.IEntity<long>
    {
        /// <summary>
        /// 自增主键
        /// </summary>
        [BsonId]
        public long ID{ get; set; }

        /// <summary>
        /// 商场ID
        /// </summary>
        public long MallID{ get; set; }
        /// <summary>
        /// 商场ID
        /// </summary>
        public long? ShopID{ get; set; }

        /// <summary>
        /// 订单ID
        /// </summary>
        public long OrderID{ get; set; }
        /// <summary>
        /// 订单编号
        /// </summary>
        public string OrderNo{ get; set; }

        /// <summary>
        /// 商品ID
        /// </summary>
        public long ProductID { get; set; }

        /// <summary>
        /// 用户ID
        /// </summary>
        public long UserID{ get; set; }

        /// <summary>
        /// 退款金额
        /// </summary>
        public double Price{ get; set; }
        /// <summary>
        /// 退款说明
        /// </summary>
        public string Node{ get; set; }
        /// <summary>
        /// 图片凭证
        /// </summary>
        public string PhotoList{ get; set; }
        /// <summary>
        /// 退款时间
        /// </summary>
        public DateTime CreateTime{ get; set; }
        /// <summary>
        /// 修改时间
        /// </summary>
        [BsonDateTimeOptions(Kind = DateTimeKind.Local)]
        public DateTime UpdateTime{ get; set; }
        /// <summary>
        /// 退款原因
        /// </summary>
        public string Reason{ get; set; }

        public Refund()
        {
            CreateTime = DateTime.Now;
            UpdateTime = DateTime.Now;
        }
    }
}
