using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShoppingMall.CMS.BusinessModel
{
    /// <summary>
    /// 规格与规格计费方式
    /// </summary>
    public class SpecAndExpenses
    {
        /// <summary>
        /// 价格
        /// </summary>
        public decimal SkuPrice { get; set; }

        /// <summary>
        /// 属性值id
        /// </summary>
        public string BasePropertyValueIds { get; set; }


    }
}
