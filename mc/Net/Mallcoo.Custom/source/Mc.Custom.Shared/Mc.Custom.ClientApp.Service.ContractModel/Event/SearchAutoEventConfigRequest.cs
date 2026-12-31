using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Custom.ClientApp.Service.ContractModel.Event
{
    public class SearchAutoEventConfigRequest: BaseRequest
    {
        /// <summary>
        /// 分组id
        /// </summary>
        public string GroupId { get; set; }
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

        public int? EventType { get; set; }
        public PageModel PageInfo { get; set; }
    }
}
