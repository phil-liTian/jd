using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Mc.PayCenter.Enum;
using MongoDB.Bson.Serialization.Attributes;
using Repository.IEntity;

namespace Mc.PayCenter.Entity.TaskModel
{
    public class OrderCloseTask: TaskBase, IEntity<string>
    {
        /// <summary>
        /// 订单id
        /// </summary>
        [BsonId]
        public string ID { get; set; }
        /// <summary>
        /// 执行时间
        /// </summary>
        [BsonDateTimeOptions(Kind = DateTimeKind.Local)]
        public DateTime RunTime { get; set; }
        [BsonDateTimeOptions(Kind = DateTimeKind.Local)]
        public DateTime CreateTime { get; set; }
        public int Interval { get; set; }

        public OrderCloseTask(string orderId,DateTime time)
        {
            Interval = 5;
            CreateTime = DateTime.Now;
            RunTime = time;
            ID = orderId;
        }

        public OrderCloseTask()
        {
        }
        public override string GetSerchKey()
        {
            return ID;
        }
    }
}
