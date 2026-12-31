using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShoppingMall.CMS.BusinessModel
{
    public class ProductExamineBacthRequest
    {
        /// <summary>
        /// 商场ID
        /// </summary>
        public long MallID { get; set; }

        /// <summary>
        /// 商品IDs
        /// </summary>
        public List<long> ProductIDs { get; set; }

        /// <summary>
        /// 商品 展示 / 隐藏
        /// </summary>
        public bool IsPass { get; set; }

        /// <summary>
        /// 驳回原因
        /// </summary>
        public string RejectReson { get; set; }
    }
}
