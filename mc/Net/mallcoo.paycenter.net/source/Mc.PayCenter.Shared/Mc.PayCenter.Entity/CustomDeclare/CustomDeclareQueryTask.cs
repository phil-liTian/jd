using Mc.PayCenter.Entity.TaskModel;
using MongoDB.Bson.Serialization.Attributes;
using Repository.IEntity;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.PayCenter.Entity.CustomDeclare
{
    /// <summary>
    /// 报关查询任务
    /// </summary>
    [BsonIgnoreExtraElements]
    public class CustomDeclareQueryTask : TaskBase,IEntity<string>
    {
        [BsonId]
        public string ID { get; set; }

        /// <summary>
        /// 重试间隔
        /// </summary>
        public int Interval { get; set; }
        /// <summary>
        /// 下次执行时间
        /// </summary>
        [BsonDateTimeOptions(Kind = DateTimeKind.Local)]
        public DateTime NextExeTime { get; set; }
        /// <summary>
        /// 重试次数
        /// </summary>
        public int RetryCount { get; set; }
        /// <summary>
        /// 错误信息
        /// </summary>
        public string ErrMsg { get; set; }
        /// <summary>
        /// 创建时间
        /// </summary>
        [BsonDateTimeOptions(Kind = DateTimeKind.Local)]
        public DateTime CreateTime { get; set; }

        public override string GetSerchKey()
        {
            return ID.ToString();
        }
    }
}
