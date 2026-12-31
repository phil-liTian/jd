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
    /// 分销解冻任务
    /// </summary>
    [BsonIgnoreExtraElements]
    public class DrpThawTask : Repository.IEntity.IAutoIncr<long>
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
        /// 商户支付账户号
        /// </summary>
        public long ShopID { get; set; }

        /// <summary>
        /// 合单支付账号
        /// </summary>
        public string TradeRebateNo { get; set; }


        /// <summary>
        /// 完结分账单号
        /// </summary>
        public string SharingOrderNo { get; set; }

        /// <summary>
        /// 执行次数
        /// </summary>
        public int ExecuteCount { get; set; }


        /// <summary>
        /// 请求参数
        /// </summary>
        public string Request { get; set; }

        /// <summary>
        /// 返回参数
        /// </summary>
        public string Response { get; set; }

        /// <summary>
        /// 任务执行 说明
        /// </summary>
        public string Msg { get; set; }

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
        /// 任务创建时间
        /// </summary>
        [BsonDateTimeOptions(Kind = DateTimeKind.Local)]
        public DateTime CreateTime { get; set; }

        /// <summary>
        /// 
        /// </summary>
        public DrpThawTask()
        {
            ExecuteStatus = ExecuteStatusEnum.WaitExecute;
            CreateTime = DateTime.Now;
            ExecuteTime = DateTime.Now;
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="mallID"></param>
        /// <param name="orderTradeID"></param>
        /// <param name="shopID"></param>
        /// <param name="tradeRebateNo"></param>
        public DrpThawTask(long mallID, long orderTradeID, long shopID, string tradeRebateNo)
        {
            MallID = mallID;
            OrderTradeID = orderTradeID;
            ShopID = shopID;
            TradeRebateNo = tradeRebateNo;
            ExecuteStatus = ExecuteStatusEnum.WaitExecute;
            CreateTime = DateTime.Now;
            ExecuteTime = DateTime.Now;
        }
    }
}
