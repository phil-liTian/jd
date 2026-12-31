using Mc.PayCenter.Entity.Common;
using Mc.PayCenter.Enum.Common;
using MongoDB.Bson.Serialization.Attributes;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.PayCenter.Entity
{
    /// <summary>
    /// 通知记录
    /// </summary>
    [BsonIgnoreExtraElements]
    public class NotifyRecord
    {
        /// <summary>
        /// 通知方式，我们现在的通知方式主要有接口调用和rabbitmq
        /// </summary>
        public NotifyType NotifyType { get; set; }

        /// <summary>
        /// Rabbitmq的配置
        /// </summary>
        public RabbitMqConfig RabbitMqConfig { get; set; }

        /// <summary>
        /// http配置
        /// </summary>
        public HttpConfig HttpConfig { get; set; }

        /// <summary>
        /// 通知时间
        /// </summary>
        public DateTime NotifyTime { get; set; }

        /// <summary>
        /// 是否通知成功
        /// </summary>
        public bool NotifySuccess { get; set; }

        /// <summary>
        /// 通知失败原因
        /// </summary>
        public string FailReason { get; set; }
    }
}
