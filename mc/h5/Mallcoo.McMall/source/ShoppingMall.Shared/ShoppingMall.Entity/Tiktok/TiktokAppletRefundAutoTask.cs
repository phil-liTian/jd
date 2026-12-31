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
    /// 审核驳回通知任务
    /// </summary>
    [BsonIgnoreExtraElements]
    public class TiktokAppletRefundAutoTask : IEntity<string>
    {
        public TiktokAppletRefundAutoTask()
        {
            ExecuteStatus = ExecuteStatusEnum.WaitExecute;
            CreateTime = DateTime.Now;
            ExecuteTime = DateTime.Now;
        }


        public TiktokAppletRefundAutoTask(long mallID, int type,string refundNo, string tiktokRefundID, string rejectReson) 
            :this()
        {
            MallID = mallID;
            RefundNo = refundNo;
            TiktokRefundID = tiktokRefundID;
            RejectReson = rejectReson;
            Type = type;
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
        /// 1 自动退 2 驳回
        /// </summary>
        public int Type { get; set; }

        /// <summary>
        /// 退款单号
        /// </summary>
        public string RefundNo { get;set; }

        /// <summary>
        /// 抖音退款单号
        /// </summary>
        public string TiktokRefundID { get;set; }

        /// <summary>
        /// 驳回原因
        /// </summary>
        public string RejectReson { get; set; }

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
