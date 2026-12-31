using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShoppingMall.CMS.BusinessModel.Request
{
    /// <summary>
    /// 流水单导出
    /// </summary>
    public class OrderDaybookExportRequest
    {
        /// <summary>
        /// 商场ID
        /// </summary>
        public long MallID { get; set; }

        /// <summary>
        /// 商户集合
        /// </summary>
        public List<long> ShopIDList { get; set; }

        /// <summary>
        /// 订单时间|月
        /// </summary>
        public DateTime OrderMonth { get; set; }

        /// <summary>
        /// 页码
        /// </summary>
        public int PageIndex { get; set; }

        /// <summary>
        /// 每页数量
        /// </summary>
        public int PageSize { get; set; }

        public OrderDaybookExportRequest()
        {
            ShopIDList = null;
        }
    }
}
