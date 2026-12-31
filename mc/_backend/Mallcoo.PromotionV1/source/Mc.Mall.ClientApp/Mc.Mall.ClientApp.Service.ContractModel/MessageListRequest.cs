using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Mall.ClientApp.Service.ContractModel
{
    public class MessageListRequest:MessageRequest
    {
        public int PageIndex { get; set; }
        public int PageSize { get; set; }
        /// <summary>
        /// 是否分页
        /// </summary>
        public bool IsPaging { get; set; }
        /// <summary>
        /// 上一页的最后一条信息的ID 
        /// </summary>
        public string LastId { get; set; }
        /// <summary>
        /// 上一页的最后一条信息的发送时间
        /// </summary>
        public DateTime? LastTime { get; set; }

        public MessageListRequest()
        {
            PageIndex = 1;
            PageSize = 20;
            IsPaging = false;
        }
    }
}
