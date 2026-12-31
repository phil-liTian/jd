using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShoppingMall.CMS.BusinessModel.Api.Response
{
    public class ProductByIdsResponse
    {
        public long ID { get; set; }
        

        public string ShopName { get; set; }

        public string Name { get; set; }

        public string Code { get; set; }

        /// <summary>
        /// 销售价
        /// </summary>
        public string SumPrice { get; set; }
        /// <summary>
        /// 划线价
        /// </summary>
        public string MarkPrice { get; set; }

        /// <summary>
        /// 库存
        /// </summary>
        public int StockCount { get; set; }

        public string Photo { get; set; }
    }
}
