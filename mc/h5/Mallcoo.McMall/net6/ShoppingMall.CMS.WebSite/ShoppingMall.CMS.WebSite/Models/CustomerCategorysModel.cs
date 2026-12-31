using ShoppingMall.CMS.BusinessModel;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace ShoppingMall.CMS.WebSite
{
    /// <summary>
    /// 商品分组视图模型
    /// </summary>
    public class CustomerCategorysModel
    {
         /// <summary>
        /// 订单领域
        /// </summary>
        public CustomerCategoryDomain CustomerCategoryDomain { get; set; }

        /// <summary>
        /// 分页信息
        /// </summary>
        public string Page { get; set; }

        /// <summary>
        /// 
        /// </summary>
        public CustomerCategorysModel()
        {
            this.CustomerCategoryDomain = new CustomerCategoryDomain();
        }
    }
}