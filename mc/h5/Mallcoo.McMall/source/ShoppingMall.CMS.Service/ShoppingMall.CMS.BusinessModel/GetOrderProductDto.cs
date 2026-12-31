using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShoppingMall.CMS.BusinessModel
{
    /// <summary>
    /// 获取订单商品
    /// </summary>
    public class GetOrderProductDto
    {
        public long OrderDetailId { get; set; }
        public string ProductName { get; set; }
        public string ProductCode { get; set; }
        public string ProductSpecCode { get; set; }
        public string PropertyValueNames { get; set; }

        public int Qty { get;set; }

    }
}
