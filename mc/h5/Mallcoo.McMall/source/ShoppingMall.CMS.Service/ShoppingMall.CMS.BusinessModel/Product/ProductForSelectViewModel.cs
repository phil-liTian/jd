using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShoppingMall.CMS.BusinessModel
{
    public class ProductForSelectViewModel
    {
        /// <summary>
        /// 商品Id
        /// </summary>
        public long Id { get; set; }
        /// <summary>
        /// 商品名称
        /// </summary>
        public string Name { get; set; }

        /// <summary>
        /// 商品编号
        /// </summary>
        public string Code { get; set; }

        /// <summary>
        /// 销售价
        /// </summary>
        public decimal SumPrice { get; set; }

        /// <summary>
        /// 商品库存
        /// </summary>
        public long StoreCount { get; set; }

        /// <summary>
        /// 商品默认图
        /// </summary>
        public string Photo { get; set; }

        /// <summary>
        /// 是否已经选择
        /// </summary>
        public bool IsSelected { get; set; }
    }
}
