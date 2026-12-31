using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShoppingMall.CMS.BusinessModel
{
    /// <summary>
    /// 商品驳回
    /// </summary>
    public class RejctOnSaleRequest
    {
        /// <summary>
        /// 商品ID
        /// </summary>
        public long ProductID { get; set; }

        /// <summary>
        /// 驳回原因
        /// </summary>
        public string RejectReson { get; set; }

        /// <summary>
        /// 商场Id
        /// </summary>
        public long MallID { get; set; }
    }
}
