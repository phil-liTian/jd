using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShoppingMall.Task.OrderService.Model.Custom
{
    /// <summary>
    /// 加企微消息推送实体
    /// </summary>
    public class WeChatActNotifyModel
    {
        /// <summary>
        /// 商场ID
        /// </summary>
        public long MallID { get; set; }

        /// <summary>
        /// 用户ID
        /// </summary>
        public long UID { get; set; }

        /// <summary>
        /// 昵称
        /// </summary>
        public string NickName { get; set; }

        /// <summary>
        /// 推送时间
        /// </summary>
        public DateTime NotifyTime { get; set; }
    }
}
