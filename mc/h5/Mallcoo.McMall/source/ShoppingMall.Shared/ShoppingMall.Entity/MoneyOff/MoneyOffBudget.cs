using Mallcoo.Lib.Enum;
using MongoDB.Bson.Serialization.Attributes;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShoppingMall.Entity
{
    /// <summary>
    /// 满减预算
    /// </summary>
    [BsonIgnoreExtraElements]
    public class MoneyOffBudget :BaseEntity, Repository.IEntity.IAutoIncr<long>
    {
        /// <summary>
        /// 主键ID
        /// </summary>
        [BsonId]
        public long ID { get; set; }

        /// <summary>
        /// 满减活动Id
        /// </summary>
        public long MoneyOffID { get; set; }

        /// <summary>
        /// 关联 MoneyOffDiscount对象 UniqueCode字段
        /// </summary>
        public string DiscountItemID { get; set; }

        /// <summary>
        /// 商场ID
        /// </summary>
        public long MallID { get; set; }

        /// <summary>
        /// 商户ID
        /// </summary>
        public long ShopID { get; set; }

        /// <summary>
        /// 总预算(单位:分) 0 标识无预算不参与活动
        /// </summary>
        public long TotalBudget { get; set; }

        /// <summary>
        /// 剩余预算(单位:分)
        /// </summary>
        public long RemainBudget { get; set; }

        /// <summary>
        /// 已使用预算(单位:分) 
        /// </summary>
        public long UsedBudget { get; set; }

        /// <summary>
        /// 状态
        /// </summary>
        public Status Status { get; set; }

        /// <summary>
        /// 
        /// </summary>
        public MoneyOffBudget()
        {
            Status = Status.Normal;
            CreateTime= DateTime.Now;
            UpdateTime = DateTime.Now;
        }
    }
}
