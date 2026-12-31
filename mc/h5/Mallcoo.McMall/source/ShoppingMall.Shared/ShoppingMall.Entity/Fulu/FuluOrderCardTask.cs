using MongoDB.Bson.Serialization.Attributes;
using ShoppingMall.Enum.Custom;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShoppingMall.Entity.Fulu
{
    /// <summary>
    /// 福禄订单获取卡密任务
    /// </summary>
    [BsonIgnoreExtraElements]
    public class FuluOrderCardTask : Repository.IEntity.IAutoIncr<long>
    {
        public FuluOrderCardTask()
        {
            ExecuteStatus = ExecuteStatusEnum.WaitExecute;
            CreateTime = DateTime.Now;
            ExecuteTime = DateTime.Now;
        }

        public FuluOrderCardTask(long mallID, string appID, long orderID,string orderNo)
            :this()
        {
            MallID = mallID;
            AppID = appID;
            OrderNo = orderNo;
            OrderID = orderID;
        }



        /// <summary>
        /// 自增主键
        /// </summary>
        [BsonId]
        public long ID { get; set; }


        /// <summary>
        /// 商场Id
        /// </summary>
        public long MallID { get;set; }

        /// <summary>
        /// 应用AppID
        /// </summary>
        public string AppID { get; set; }

        /// <summary>
        /// 订单ID
        /// </summary>
        public long OrderID { get;set; }
        

        /// <summary>
        /// 订单号
        /// </summary>
        public string OrderNo { get;set; }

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
        /// 执行状态 
        /// </summary>
        public ExecuteStatusEnum ExecuteStatus { get; set; }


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
