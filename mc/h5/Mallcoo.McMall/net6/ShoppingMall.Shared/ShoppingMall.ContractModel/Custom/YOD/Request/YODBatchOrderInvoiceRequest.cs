using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShoppingMall.ContractModel.Custom.YOD.Request
{
    /// <summary>
    /// 获取批量订单发票信息
    /// </summary>
    public class YODBatchOrderInvoiceRequest
    {
        /// <summary>
        /// 商场ID
        /// </summary>
        public long MallID { get; set; }

        /// <summary>
        /// 批量订单ID集合
        /// </summary>
        public List<long> OrderIDList { get; set; }
    }
}
