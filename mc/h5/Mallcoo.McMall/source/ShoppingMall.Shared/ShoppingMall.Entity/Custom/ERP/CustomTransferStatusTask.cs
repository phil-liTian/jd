using MongoDB.Bson.Serialization.Attributes;
using ShoppingMall.Enum.Custom;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShoppingMall.Entity.Custom.ERP
{

    /// <summary>
    /// 移库单状态变更任务表
    /// </summary>
    [BsonIgnoreExtraElements]
    public class CustomTransferStatusTask : Repository.IEntity.IAutoIncr<long>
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
        /// 移库单单号
        /// </summary>
        public string TransferNo { get; set; }

        /// <summary>
        /// 定制单ID
        /// </summary>
        public long COrderID { get; set; }

        /// <summary>
        /// 订单编号
        /// </summary>
        public string OrderNo { get; set; }

        /// <summary>
        /// 移库酒窖ID
        /// </summary>
        public long CellarID { get; set; }

        /// <summary>
        /// 订单ID
        /// </summary>
        public long OrderTransferID { get; set; }

        /// <summary>
        /// 移库单状态
        /// </summary>
        public TransferStatusEnum TransferStatus { get; set; }

        /// <summary>
        /// 执行时间
        /// </summary>
        [BsonDateTimeOptions(Kind = DateTimeKind.Local)]
        public DateTime ExecuteTime { get; set; }

        /// <summary>
        /// 执行状态  1 待执行 3 执行中 10 执行成功 20 执行失败
        /// </summary>
        public ExecuteStatusEnum ExecuteStatus { get; set; }

        /// <summary>
        /// 执行次数
        /// </summary>
        public int ExecuteCount { get; set; }

        /// <summary>
        /// 
        /// </summary>
        public string Msg { get; set; }


        /// <summary>
        /// 任务创建时间
        /// </summary>
        [BsonDateTimeOptions(Kind = DateTimeKind.Local)]
        public DateTime CreateTime { get; set; }

        /// <summary>
        /// 
        /// </summary>
        public CustomTransferStatusTask()
        {
            ExecuteStatus = ExecuteStatusEnum.WaitExecute;
            CreateTime = DateTime.Now;
            ExecuteTime = DateTime.Now;
        }

        public CustomTransferStatusTask(long mallID, string transferNo, long cOrderID, string orderNo, long cellarID, long orderTransferID, TransferStatusEnum transferStatus)
        {
            MallID = mallID;
            TransferNo = transferNo;
            COrderID = cOrderID;
            OrderNo = orderNo;
            CellarID = cellarID;
            OrderTransferID = orderTransferID;
            TransferStatus = transferStatus;
            ExecuteStatus = ExecuteStatusEnum.WaitExecute;
            CreateTime = DateTime.Now;
            ExecuteTime = DateTime.Now;
        }

    }
}
