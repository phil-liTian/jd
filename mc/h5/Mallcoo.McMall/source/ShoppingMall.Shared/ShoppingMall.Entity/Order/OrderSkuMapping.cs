using Mallcoo.Lib.Enum;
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
    /// 猫酷订单与第三方订单关联表
    /// </summary>
    [BsonIgnoreExtraElements]
    public class OrderSkuMapping : Repository.IEntity.IAutoIncr<long>
    {
        /// <summary>
        /// 自增主键
        /// </summary>
        [BsonId]
        public long ID { get; set; }

        /// <summary>
        /// 猫酷订单ID
        /// </summary>
        public long OrderID { get; set; }

        /// <summary>
        /// 猫酷订单明细ID
        /// </summary>
        public long OrderDetailID { get; set; }

        /// <summary>
        /// 第三方订单ID
        /// 1. 京东开普勒订单，会拆单，由接口返回后修改
        /// </summary>
        public string ThirdPartyOrderNo { get; set; }

        /// <summary>
        /// 第三方父类订单号，比如A订单拆分成B,C， 那么这里会记录B的父订单号A
        /// </summary>
        public string ParentTPOrderNo { get; set; }

        /// <summary>
        /// 第三方订单状态
        /// </summary>
        public ThirdPartyOrderStatus ThirdPartyOrderStatus { get; set; }

        /// <summary>
        /// 第三方商品规格ID
        /// </summary>
        public long ThirdPartySkuID { get; set; }

        /// <summary>
        /// 订单应收金额
        /// </summary>
        public decimal ReceivableAmount { get; set; }

        /// <summary>
        /// 创建时间
        /// </summary>
        [BsonDateTimeOptions(Kind = DateTimeKind.Local)]
        public DateTime CreateTIme { get; set; }

        /// <summary>
        /// 用于标记商品是猫酷商品，还是第三方商品
        /// </summary>
        public ProductSource3TP ProductSource3TP { get; set; }

        public OrderSkuMapping()
        {
            CreateTIme = DateTime.Now;
        }
    }
}
