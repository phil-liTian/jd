using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShoppingMall.Task.OrderService.ClientMessage.SDK.Request
{
    public abstract class RequestBase
    {
        /// <summary>
        /// 商场ID
        /// </summary>
        public  long MallId { get; set; }
        /// <summary>
        /// 用户ID
        /// </summary>
        public long UserId { get; set; }

        /// <summary>
        /// 消息模板ID
        /// </summary>
        public  string BusinessModuleId { get; set; }
        /// <summary>
        /// 消息节点ID
        /// </summary>
        public  string BusinessNodeId { get; set; }
        /// <summary>
        /// 消息体参数
        /// </summary>
        public Dictionary<string, string> Parameters { get; set; }
           
    }
}
