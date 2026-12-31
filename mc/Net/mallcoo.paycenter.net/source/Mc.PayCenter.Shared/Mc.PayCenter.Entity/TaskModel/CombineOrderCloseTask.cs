using MongoDB.Bson.Serialization.Attributes;
using Repository.IEntity;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.PayCenter.Entity.TaskModel
{
    public class CombineOrderCloseTask : TaskBase, IEntity<string>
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

        public CombineOrderCloseTask(string combineOrderId, DateTime time)
        {
            Interval = 5;
            CreateTime = DateTime.Now;
            RunTime = time;
            ID = combineOrderId;
        }

        public CombineOrderCloseTask()
        {

        }
        public override string GetSerchKey()
        {
            return ID;
        }
    }
}
