using MongoDB.Bson.Serialization.Attributes;
using ShoppingMall.Enum.Custom;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShoppingMall.Entity.Custom.YOD.TaskEntity
{
    /// <summary>
    /// 分销分账任务
    /// </summary>
    [BsonIgnoreExtraElements]
    public class DrpSubAccountTask : Repository.IEntity.IAutoIncr<long>
    {
        /// <summary>
        /// 主键Id
        /// </summary>
        [BsonId]
        public long ID { get; set; }

        /// <summary>
        /// 商场ID
        /// </summary>
        public long MallID { get; set; }

        /// <summary>
        /// 交易单ID
        /// </summary>
        public long OrderTradeID { get; set; }

        /// <summary>
        /// 分销订单ID
        /// </summary>
        public long OrderID { get; set; }

        /// <summary>
        /// 分销订单ItemID
        /// </summary>
        public long OrderItemID { get; set; }


        /// <summary>
        /// 经销商账户ID 或者平台Id
        /// </summary>
        public long ShopID { get; set; }

        
        /// <summary>
        /// 合单支付 单号
        /// </summary>
        public string TradeRebateNo { get; set; }

        /// <summary>
        /// 
        /// </summary>
        public string Msg { get; set; }

        /// <summary>
        /// 请求参数
        /// </summary>
        public string Request { get; set; }

        /// <summary>
        /// 返回参数
        /// </summary>
        public string Response { get; set; }

        /// <summary>
        /// 执行次数
        /// </summary>
        public int ExecuteCount { get; set; }

        /// <summary>
        /// 执行时间
        /// </summary>
        [BsonDateTimeOptions(Kind = DateTimeKind.Local)]
        public DateTime ExecuteTime { get; set; }

        /// <summary>
        /// 执行状态 1 不可执行 2 待执行 3 执行中 10 执行成功 99 执行失败
        /// </summary>
        public ExecuteStatusEnum ExecuteStatus { get; set; }

        /// <summary>
        /// 自用提货
        /// </summary>
        public bool SelfBuy { get; set; }


        /// <summary>
        /// 任务创建时间
        /// </summary>
        [BsonDateTimeOptions(Kind = DateTimeKind.Local)]
        public DateTime CreateTime { get; set; }

        public DrpSubAccountTask()
        {
            ExecuteStatus = ExecuteStatusEnum.WaitExecute;
            CreateTime = DateTime.Now;
            ExecuteTime = DateTime.Now.AddDays(15);
        }

        public DrpSubAccountTask(long mallID, long orderTradeID,string tradeRebateNo, long ordeID,long orderItemID,long shopID, bool selfBuy)
        {
            MallID = mallID;
            OrderTradeID = orderTradeID;
            TradeRebateNo = tradeRebateNo;
            OrderID = ordeID;
            OrderItemID = orderItemID;
            ShopID = shopID;
            SelfBuy = selfBuy;
            ExecuteStatus = ExecuteStatusEnum.WaitExecute;
            CreateTime = DateTime.Now;
            ExecuteTime = DateTime.Now.AddMinutes(5);
        }
    }
}
