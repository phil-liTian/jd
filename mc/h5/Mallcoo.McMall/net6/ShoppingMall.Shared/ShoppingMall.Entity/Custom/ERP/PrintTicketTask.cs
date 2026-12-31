using MongoDB.Bson.Serialization.Attributes;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShoppingMall.Entity.Custom.ERP
{

    /// <summary>
    /// 小票打印任务
    /// </summary>
    [BsonIgnoreExtraElements]
    public class PrintTicketTask :  Repository.IEntity.IAutoIncr<long>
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
        /// 商户ID
        /// </summary>
        public long ShopID { get; set; }

        /// <summary>
        /// 发货方式  1 物流； 2 寄存； 3 转库； 4 出库；
        /// </summary>
        public int DeliverType { get; set; }

        /// <summary>
        /// 订单ID
        /// </summary>
        public long OrderID { get; set; }

        /// <summary>
        /// 任务发起人ID
        /// </summary>
        public long PrintUserID { get; set; }

        /// <summary>
        /// 执行状态【1、排队中；2、处理中；3、处理成功；4、处理失败】
        /// </summary>
        public int ExecuteStatus { get; set; }

        /// <summary>
        /// 处理内容
        /// </summary>
        public int ExecuteContent { get; set; }

        /// <summary>
        /// 总共可执行次数
        /// </summary>
        public int ExecuteTotalCount { get; set; }

        /// <summary>
        /// 剩余可执行次数
        /// </summary>
        public int ExecuteRemainCount { get; set; }

        /// <summary>
        /// 描述
        /// </summary>
        public string Desc { get; set; }

        /// <summary>
        /// 创建时间
        /// </summary>
        [BsonDateTimeOptions(Kind = DateTimeKind.Local)]
        public DateTime CreateTime { get; set; }


        /// <summary>
        /// 执行时间
        /// </summary>
        [BsonDateTimeOptions(Kind = DateTimeKind.Local)]
        public DateTime ExecuteTime { get; set; }

        public PrintTicketTask()
        {
            CreateTime = DateTime.Now ;
            ExecuteTotalCount=3;
            ExecuteRemainCount=3;
            ExecuteStatus=1;
        }

        public PrintTicketTask(long mallID, long shopID, int deliverType, long orderID, long printUserID)
        {
            MallID = mallID;
            ShopID = shopID;
            DeliverType = deliverType;
            OrderID = orderID;
            PrintUserID = printUserID;
            CreateTime = DateTime.Now;
            ExecuteTotalCount = 3;
            ExecuteRemainCount = 3;
            ExecuteStatus = 1;
        }
    }
}
