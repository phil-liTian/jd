using Mallcoo.Lib.Enum;
using MongoDB.Bson.Serialization.Attributes;
using ShoppingMall.Enum.BatchCustom;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShoppingMall.Entity.BatchCustom
{
    /// <summary>
    /// 批量定制单相关事件
    /// </summary>
    [BsonIgnoreExtraElements]
    public class BatchCustomOrderEvent : Repository.IEntity.IAutoIncr<long>
    {
        /// <summary>
        /// 
        /// </summary>
        public BatchCustomOrderEvent()
        {
            ExecuteTime=DateTime.Now;
            CreateTime = DateTime.Now;
            UpdateTime = DateTime.Now;
            Status = Status.Normal;
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="mallID"></param>
        /// <param name="batchOrderNo"></param>
        /// <param name="eventType"></param>
        public BatchCustomOrderEvent(long mallID, string batchOrderNo, BCOrderEvent eventType)
            :this()
        {
            MallID = mallID;
            BatchOrderNo = batchOrderNo;
            EventType = eventType;
        }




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
        /// 批量定制单Id
        /// </summary>
        public string BatchOrderNo { get; set; }

        /// <summary>
        /// 事件类型
        /// </summary>
        public BCOrderEvent EventType { get;set; }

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

    }
}
