using ShoppingMall.Entity;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShoppingMall.CMS.BusinessModel
{
    public class CustomerCategoryDomain
    {
        /// <summary>
        /// 当前列表对应的父级分类列表（当只查询子分类时有值）
        /// </summary>
        public List<CustomerCategory> ParentCustomerCategorys { get; set; }

        /// <summary>
        /// 当前列表
        /// </summary>
        public List<CustomerCategory> CustomerCategorys { get; set; }

        /// <summary>
        /// 当前列表拥有的子分类列表（当只查询父分类时有值）
        /// </summary>
        public List<CustomerCategory> ChildCustomerCategorys { get; set; }


        public int CustomerCategoryCount { get; set; }

        public CustomerCategoryDomain()
        {
            this.CustomerCategorys = new List<CustomerCategory>();
        }
    }
}
