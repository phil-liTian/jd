using MongoDB.Bson.Serialization.Attributes;
using Repository.IEntity;
using ShoppingMall.Enum.Custom;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShoppingMall.Entity.Tiktok
{
    /// <summary>
    /// 抖音订单核销状态同步任务
    /// </summary>
    [BsonIgnoreExtraElements]
    public class TiktokVerifyStatusSyncTask : IEntity<string>
    {
        public TiktokVerifyStatusSyncTask()
        {
            ExecuteStatus = ExecuteStatusEnum.WaitExecute;
            CreateTime = DateTime.Now;
            ExecuteTime = DateTime.Now;
        }

        public TiktokVerifyStatusSyncTask(long mallID, long orderID, long orderDetailID, long couponOrderDetailID, int syncType)
            :this()
        {
            MallID = mallID;
            OrderID = orderID;
            OrderDetailID = orderDetailID;
            CouponOrderDetailID = couponOrderDetailID;
            SyncType = syncType;
        }



        /// <summary>
        /// ID
        /// </summary>
        [BsonRepresentation(MongoDB.Bson.BsonType.ObjectId)]
        [BsonId]
        public string ID { get; set; }

        /// <summary>
        /// 商场ID
        /// </summary>
        public long MallID { get; set; }


        /// <summary>
        /// 核销方（1:不用核销 2：商场 3：商家）
        /// </summary>
        public int Verification { get; set; }


        /// <summary>
        /// 核销商场
        /// </summary>
        public long OperatorMalllID { get; set; }

        /// <summary>
        /// 核销商户
        /// </summary>
        public long OperatorShopID { get; set; }

        /// <summary>
        /// 订单Id
        /// </summary>
        public long OrderID { get;set; }

        /// <summary>
        /// 订单明细Id
        /// </summary>
        public long OrderDetailID { get;set; }

        /// <summary>
        /// 订单券明细表Id
        /// </summary>
        public long CouponOrderDetailID { get;set; }

        /// <summary>
        /// 同步类型 1 核销 2 撤销核销
        /// </summary>
        public int SyncType { get; set; }

        /// <summary>
        /// 执行时间
        /// </summary>
        [BsonDateTimeOptions(Kind = DateTimeKind.Local)]
        public DateTime ExecuteTime { get; set; }

        /// <summary>
        /// 执行状态 
        /// </summary>
        public ExecuteStatusEnum ExecuteStatus { get; set; }

        /// <summary>
        /// 执行次数
        /// </summary>
        public int ExecuteCount { get; set; }
        /// <summary>
        /// 任务创建时间
        /// </summary>
        [BsonDateTimeOptions(Kind = DateTimeKind.Local)]
        public DateTime CreateTime { get; set; }

        /// <summary>
        /// 任务执行描述
        /// </summary>
        public string Msg { get; set; }
    }
}
