using Mc.PayCenter.Entity.TaskModel;
using Mc.PayCenter.Enum;
using MongoDB.Bson.Serialization.Attributes;
using Repository.IEntity;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.PayCenter.Entity.Sharing
{
    public class SharingOrderReturnQueryTask : TaskBase, IEntity<String>
    {
        /// <summary>
        /// 回退单号
        /// </summary>
        [BsonId]
        public string ID { get; set; }
        /// <summary>
        /// 重试间隔
        /// </summary>
        public int Interval { get; set; }
        /// <summary>
        /// 下次执行时间
        /// </summary>
        public DateTime NextExeTime { get; set; }
        /// <summary>
        /// 重试次数
        /// </summary>
        public int RetryCount { get; set; }

        public long MallId { get; set; }

        public int Channel { get; set; }


        public override string GetSerchKey()
        {
            return ID;
        }
    }
}
