using Mc.Mall.Enum;
using MongoDB.Bson.Serialization.Attributes;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShoppingMall.Entity.MemberPromotion
{
    /// <summary>
    /// 会员优惠预算扣减记录
    /// </summary>
    [BsonIgnoreExtraElements]
    public class MemberBudgetRecord : BaseEntity, Repository.IEntity.IAutoIncr<long>
    {
        /// <summary>
        /// 主键ID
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
        public string OrderTradeNo { get; set; }

        /// <summary>
        /// 活动ID
        /// </summary>
        public long ActID { get; set; }

        /// <summary>
        /// 扣减预算 
        /// </summary>
        public long Budget { get; set; }


        /// <summary>
        /// 是否退回
        /// </summary>
        public bool IsReturned { get; set; }

        /// <summary>
        /// 状态
        /// </summary>
        public Status Status { get; set; }

        /// <summary>
        /// 
        /// </summary>
        public MemberBudgetRecord()
        {
            Status = Status.Normal;
            CreateTime = DateTime.Now;
            UpdateTime = DateTime.Now;
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="mallID"></param>
        /// <param name="orderTradeNo"></param>
        /// <param name="actID"></param>
        /// <param name="budget"></param>
        /// <param name="budgetID"></param>
        public MemberBudgetRecord(long mallID, string orderTradeNo, long actID, long budget)
            : this()
        {
            MallID = mallID;
            ActID = actID;
            Budget = budget;
            OrderTradeNo = orderTradeNo;
        }
    }
}
