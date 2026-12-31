using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShoppingMall.ContractModel.ShoppingService.Order
{
    public class GetCompletedOrderRequest: BaseRequest
    {
        /// <summary>
        /// 商场ID
        /// </summary>
        public long MallID { get; set; }

        #region 收货时间
        /// <summary>
        /// 确认收货时间[开始]
        /// </summary>
        public DateTime? ReceiptTimeStart { get; set; }

        /// <summary>
        /// 确认收货时间[结束]
        /// </summary>
        public DateTime? ReceiptTimeEnd { get; set; }
        #endregion

        /// <summary>
        /// 页码
        /// </summary>
        public int pageIndex { get; set; }

        /// <summary>
        /// 页数
        /// </summary>
        public int pageSize { get; set; }

    }
}
