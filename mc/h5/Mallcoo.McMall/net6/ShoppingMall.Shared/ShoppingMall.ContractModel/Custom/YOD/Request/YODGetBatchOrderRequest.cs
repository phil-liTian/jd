using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShoppingMall.ContractModel.Custom.YOD.Request
{
    /// <summary>
    /// 获取用户批量订单信息
    /// </summary>
    public class YODGetBatchOrderRequest
    {
        /// <summary>
        /// 商场ID
        /// </summary>
        public long MallID { get; set; }

        /// <summary>
        /// 用户ID
        /// </summary>
        public long UserID { get; set; }

        /// <summary>
        /// 订单ID
        /// </summary>
        public long? OrderID { get; set; }

        /// <summary>
        /// 订单日期
        /// </summary>
        public string OrderTime { get; set; }
    }
}
