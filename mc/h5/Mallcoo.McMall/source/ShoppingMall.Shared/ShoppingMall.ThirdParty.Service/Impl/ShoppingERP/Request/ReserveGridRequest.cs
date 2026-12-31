using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShoppingMall.ThirdParty.Service.Impl.ShoppingERP.Request
{
    /// <summary>
    /// 预定网格接口入参
    /// </summary>
    public class ReserveGridRequest:ERPRequest
    {
        /// <summary>
        /// 寄存方式唯一标识
        /// </summary>
        public string DUniqueID { get; set; }

        /// <summary>
        /// 预定数量
        /// </summary>
        public int Quantity { get; set; }


        /// <summary>
        /// 用户ID
        /// </summary>
        public long UserID { get; set; }

        /// <summary>
        /// 酒窖ID
        /// </summary>
        public long WineCellarID { get; set; }
    }
}
