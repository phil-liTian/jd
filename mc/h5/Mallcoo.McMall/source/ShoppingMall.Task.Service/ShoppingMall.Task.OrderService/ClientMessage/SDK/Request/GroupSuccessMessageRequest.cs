using Microsoft.SqlServer.Server;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShoppingMall.Task.OrderService.ClientMessage.SDK.Request
{
    /// <summary>
    /// 拼团成功
    /// </summary>
    public class GroupSuccessMessageRequest : RequestBase
    {
        /// <summary>
        /// 商场ID
        /// </summary>
        public long mallid { get; set; }
        /// <summary>
        /// 订单id
        /// </summary>
        public long orderid { get; set; }
        /// <summary>
        /// 拼团价格
        /// </summary>
        public string pricedesc { get; set; }
        /// <summary>
        /// 商品名称
        /// </summary>
        public string productname { get; set; }
        /// <summary>
        /// 参与人员
        /// </summary>
        public string joinnames { get; set; }
        /// <summary>
        /// 拼团订单号
        /// </summary>
        public string grouporderno { get; set; }

        public GroupSuccessMessageRequest() {
            this.BusinessModuleId = "shoppingmall";
            this.BusinessNodeId = "shoppingmall_groupsuccess";
        }
    }
}
