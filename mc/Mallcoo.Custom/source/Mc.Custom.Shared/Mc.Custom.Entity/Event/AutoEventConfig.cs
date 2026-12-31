using MongoDB.Bson.Serialization.Attributes;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Custom.Entity.Event
{
    [BsonIgnoreExtraElements]
    public class AutoEventConfig: LBaseMPEntity
    {
        public string exchangeType { get; set; }
        /// <summary>
        /// 分组id
        /// </summary>
        public string GroupId { get; set; }
        /// <summary>
        /// 自定义事件处理地址
        /// </summary>
        public string Url { get; set; }

        /// <summary>
        /// 事件id
        /// </summary>
        public string EventId { get; set; }

        /// <summary>
        /// 事件名称
        /// </summary>
        public string EventName { get; set; }

        /// <summary>
        /// 交换机名称
        /// </summary>
        public string ExChangeName { get; set; }

        /// <summary>
        /// 路由Key
        /// </summary>
        public string RouteKey { get; set; }

        /// <summary>
        /// 队列名称
        /// </summary>
        public string QueueName { get; set; }

        /// <summary>
        /// 扩展配置Key
        /// </summary>
        public string MallExConfigKey { get; set; }

        /// <summary>
        /// 事件类型
        /// 1：添加订阅
        /// 0：取消订阅
        /// </summary>
        public int? EventType { get; set; }
        /// <summary>
        /// 订阅数量
        /// </summary>
        public int ServiceCount { get; set; }
        /// <summary>
        /// MQ服务器地址
        /// </summary>
        public string MQConnectionStr { get; set; }
        /// <summary>
        /// 当前配置适用mallid
        /// </summary>
        public List<long> execMallids { get; set; }
        /// <summary>
        /// 附加参数
        /// </summary>
        public Dictionary<string,string> ExtendConfig { get; set; }
    }
}
