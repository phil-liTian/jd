using ShoppingMall.CMS.BusinessModel;
using ShoppingMall.Entity;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace ShoppingMall.CMS.WebSite
{
    /// <summary>
    /// 商场商品视图模型
    /// </summary>
    public class MallProductModel
    {
        /// <summary>
        /// 订单领域
        /// </summary>
        public ProductDomain ProductDomain { get; set; }

        /// <summary>
        /// 分页信息
        /// </summary>
        public string Page { get; set; }

        /// <summary>
        /// 商场商品视图模型
        /// </summary>
        public MallProductModel()
        {

        }
    }
}