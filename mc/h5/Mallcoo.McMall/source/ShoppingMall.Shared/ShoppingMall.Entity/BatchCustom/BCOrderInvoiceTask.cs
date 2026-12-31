using Mallcoo.Lib.Enum;
using MongoDB.Bson.Serialization.Attributes;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShoppingMall.Entity.BatchCustom
{
    /// <summary>
    /// 批量下单开票任务
    /// </summary>
    [BsonIgnoreExtraElements]
    public class BCOrderInvoiceTask : Repository.IEntity.IAutoIncr<long>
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
        public long OrderTradeID { get; set; }

        /// <summary>
        /// 开票单号
        /// </summary>
        public string InvoiceNo { get; set; }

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
        /// 任务状态
        /// </summary>
        public Status Status { get; set; }

        /// <summary>
        /// 创建时间
        /// </summary>

        [BsonDateTimeOptions(Kind = DateTimeKind.Local)]
        public DateTime CreateTime { get; set; }

        /// <summary>
        /// 更新时间
        /// </summary>

        [BsonDateTimeOptions(Kind = DateTimeKind.Local)]
        public DateTime UpdateTime { get; set; }

        public BCOrderInvoiceTask()
        {
            Status = Status.Normal;
            CreateTime = DateTime.Now;
            UpdateTime = DateTime.Now;
            ExecuteTime = DateTime.Now;
        }

        public BCOrderInvoiceTask(long mallID, long shopID, long orderTradeID)
        {
            MallID = mallID;
            ShopID = shopID;
            OrderTradeID = orderTradeID;
            Status = Status.Normal;
            CreateTime = DateTime.Now;
            UpdateTime = DateTime.Now;
            ExecuteTime = DateTime.Now.AddMinutes(1);
        }
    }
}
