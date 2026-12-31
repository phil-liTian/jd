using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShoppingMall.ThirdParty.Service.Impl.ShoppingERP.Request
{
    /// <summary>
    /// 确认使用预定的网格接口入参
    /// </summary>
    public class UseGridRequest:ERPRequest
    {
        /// <summary>
        /// 转库单ID
        /// </summary>
        public long TransferID { get; set; }

        /// <summary>
        /// 用户ID
        /// </summary>
        public long UserId { get; set; }
    }
}
