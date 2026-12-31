using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShoppingMall.Task.OrderService.ClientMessage.SDK.Request.Custom
{
    /// <summary>
    /// 酒窖单到期提醒
    /// </summary>
    public class CellarExpireNotifyRequest : RequestBase
    {
        /// <summary>
        /// 商场ID
        /// </summary>
        public long mallid { get; set; }

        /// <summary>
        /// 订单编号
        /// </summary>
        public string orderno { get; set; }


        /// <summary>
        /// 商品名称
        /// </summary>
        public string productname { get; set; }

        /// <summary>
        /// 储存方式
        /// </summary>
        public string depositname { get; set; }

        /// <summary>
        /// 寄存数量
        /// </summary>
        public int quantity { get; set; }

        /// <summary>
        /// 过期时间
        /// </summary>
        public string expiretime { get; set; }

        /// <summary>
        /// 构造
        /// </summary>
        public CellarExpireNotifyRequest()
        {
            this.BusinessModuleId = "shoppingmall";
            this.BusinessNodeId = "cellar_expire";
        }
    }
}
