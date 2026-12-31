using MongoDB.Bson.Serialization.Attributes;
using ShoppingMall.Enum.Custom;
using System;

namespace ShoppingMall.Entity
{
    /// <summary>
    /// 订单受理任务
    /// </summary>
    [BsonIgnoreExtraElements]
    public class OrderAcceptTask : Repository.IEntity.IAutoIncr<long>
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
        /// 商户ID
        /// </summary>
        public long ShopID { get; set; }

        /// <summary>
        /// 订单ID
        /// </summary>
        public long OrderID { get; set; }

        /// <summary>
        /// 订单编号
        /// </summary>
        public string OrderNo { get; set; }

        /// <summary>
        /// 批次号
        /// </summary>
        public string BatchNbr { get; set; }

        /// <summary>
        /// 执行状态 
        /// </summary>
        public ExecuteStatusEnum ExecuteStatus { get; set; }

        /// <summary>
        /// 执行时间
        /// </summary>
        [BsonDateTimeOptions(Kind = DateTimeKind.Local)]
        public DateTime ExecuteTime { get; set; }

        /// <summary>
        /// 执行次数
        /// </summary>
        public int ExecuteCount { get; set; }

        /// <summary>
        /// 执行内容
        /// </summary>
        public string Msg { get; set; }

        /// <summary>
        /// 创建时间
        /// </summary>
        [BsonDateTimeOptions(Kind = DateTimeKind.Local)]
        public DateTime CreateTime { get; set; }


        /// <summary>
        /// 创建人ID
        /// </summary>
        public long CreatorID { get; set; }


        /// <summary>
        /// 创建人昵称
        /// </summary>
        public string Creator { get; set; }

        /// <summary>
        /// 
        /// </summary>
        public OrderAcceptTask()
        {
            CreateTime = DateTime.Now;
            ExecuteTime = DateTime.Now;
            ExecuteStatus = ExecuteStatusEnum.WaitExecute;
        }

        public OrderAcceptTask(long mallID, long shopID, long orderID, string orderNo, string batchNbr, long creatorID, string creator)
        {
            CreatorID = creatorID;
            Creator = creator;
            MallID = mallID;
            ShopID = shopID;
            OrderID = orderID;
            OrderNo = orderNo;
            BatchNbr = batchNbr;
            CreateTime = DateTime.Now;
            ExecuteTime = DateTime.Now;
            ExecuteStatus = ExecuteStatusEnum.WaitExecute;
        }

    }
}
