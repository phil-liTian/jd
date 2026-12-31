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
    /// 猫酷退款单与第三方退款单关联表
    /// </summary>
    [BsonIgnoreExtraElements]
    public class Refund3TPMapping : Repository.IEntity.IAutoIncr<long>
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
        /// 猫酷退款单ID
        /// </summary>
        public long ReturnOrderID { get; set; }

        /// <summary>
        /// 猫酷订单明细ID
        /// </summary>
        public long OrderDetailID { get; set; }

        /// <summary>
        /// 猫酷退款单明细ID
        /// </summary>
        public long ReturnOrderDetailID { get; set; }

        /// <summary>
        /// 第三方订单ID
        /// </summary>
        public string ThirdPartyOrderNo { get; set; }
        
        /// <summary>
        /// 第三方商品规格ID
        /// </summary>
        public long ThirdPartySkuID { get; set; }
        
        /// <summary>
        /// 第三方售后单申请ID，用于异步接口
        /// 1. 开普勒售后申请接口，仅同步返回申请ID，通过MQ同步服务ID
        /// </summary>
        public string ApplyID { get; set; }

        /// <summary>
        /// 第三方售后单ID
        /// </summary>
        public string ServiceID { get; set; } 

        /// <summary>
        /// 第三方售后单状态
        /// </summary>
        public ThirdPartyReturnOrderStatus ThirdPartyReturnOrderStatus { get; set; }

        /// <summary>
        /// 用于标记商品是猫酷商品，还是第三方商品
        /// </summary>
        public ProductSource3TP productSource3TP { get; set; }

        /// <summary>
        /// 创建时间
        /// </summary>
        [BsonDateTimeOptions(Kind = DateTimeKind.Local)]
        public DateTime CreateTIme { get; set; }

        public Refund3TPMapping()
        {
            CreateTIme = DateTime.Now;
        }
    }
}
