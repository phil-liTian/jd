using MongoDB.Bson.Serialization.Attributes;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShoppingMall.Entity
{
    /// <summary>
    /// 订单商品快照
    /// </summary>
    [BsonIgnoreExtraElements]
    public class OrderProductSnapshoot : Repository.IEntity.IAutoIncr<long>
    {
        /// <summary>
        /// 自增主键
        /// </summary>
        [BsonId]
        public long ID { get; set; }

        /// <summary>
        /// 订单流水号
        /// </summary>
        public string OrderTradeNo { get; set; }

        /// <summary>
        /// 订单商品Product快照
        /// </summary>
        public string ProductJsonStr { get; set; }

        /// <summary>
        /// 定制商品活动快照
        /// </summary>
        public string CustomActivity { get; set; }

        /// <summary>
        /// 定制商品活动配置
        /// </summary>
        public string CustomCofigs { get; set; }

        /// <summary>
        /// 定制寄存配置
        /// </summary>
        public string DepositConfig { get; set; }
    }
}
