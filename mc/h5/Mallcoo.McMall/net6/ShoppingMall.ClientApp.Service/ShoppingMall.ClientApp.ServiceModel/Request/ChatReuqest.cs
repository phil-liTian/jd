using Raven.Rpc.IContractModel;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShoppingMall.ClientApp.ServiceModel.Request
{
    /// <summary>
    /// 智能回话接口入参
    /// </summary>
    public class ChatReuqest : RequestModel
    {
        /// <summary>
        /// 商场ID
        /// </summary>
        public long MallID { get; set; }

        /// <summary>
        /// 用户输入内容
        /// </summary>
        public string Content { get; set; }

        /// <summary>
        /// 订单ID 选择用户订单时
        /// </summary>
        public long OrderID { get; set; }

        /// <summary>
        /// 会话ID
        /// </summary>
        public string SessionID { get; set; }
    }
}
