using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShoppingMall.Task.OrderService.MPMessage.SDK.request
{
    public class MgMessageRequest
    {
        /// <summary>
        /// 发送用户
        /// </summary>
        public List<long> UserIds { get; set; }
        /// <summary>
        /// 发送类型
        /// </summary>
        public string TemplateMsgType { get; set; }

        /// <summary>
        /// 参数字典
        /// </summary>
        public Dictionary<string,string> Parameters { get; set; }

    }
}
