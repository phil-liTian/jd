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
    /// 满减预算扣减记录
    /// </summary>
    [BsonIgnoreExtraElements]
    public class MoneyOffBudgetRecord : BaseEntity, Repository.IEntity.IAutoIncr<long>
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
        /// 满减活动ID
        /// </summary>
        public long MoneyOffID { get; set; }

        /// <summary>
        /// 扣减预算 
        /// </summary>
        public long Budget { get; set; }

        /// <summary>
        /// 扣减预算ID ，若为0则，扣减总预算
        /// </summary>
        public long BudgetID { get; set; }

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
        public MoneyOffBudgetRecord()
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
        /// <param name="moneyOffID"></param>
        /// <param name="budget"></param>
        /// <param name="budgetID"></param>
        public MoneyOffBudgetRecord(long mallID,string orderTradeNo,long moneyOffID, long budget, long budgetID)
            :this()
        {
            MallID = mallID;
            MoneyOffID = moneyOffID;
            Budget = budget;
            BudgetID = budgetID;
            OrderTradeNo = orderTradeNo;
        }
    }
}
