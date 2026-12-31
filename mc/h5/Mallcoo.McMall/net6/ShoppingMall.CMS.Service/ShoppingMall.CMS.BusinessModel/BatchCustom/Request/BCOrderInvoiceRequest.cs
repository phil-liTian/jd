using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShoppingMall.CMS.BusinessModel.BatchCustom.Request
{
    /// <summary>
    /// 获取批量下单发票信息
    /// </summary>
    public class BCOrderInvoiceRequest
    {
        /// <summary>
        /// 商场ID
        /// </summary>
        public long MallID { get; set; }

        /// <summary>
        /// 交易单Id
        /// </summary>
        public long OrderTradeID { get; set; }
    }
}
