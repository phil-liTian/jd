using ShoppingMall.Entity;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShoppingMall.CMS.BusinessModel
{
    /// <summary>
    /// 商品查看
    /// </summary>
    public class ProductShowDomain
    {
        /// <summary>
        /// 商品
        /// </summary>
        public Product Product { get; set; }

        /// <summary>
        /// 商品类型
        /// </summary>
        public ProductType ProductType { get; set; }

        /// <summary>
        /// 品牌
        /// </summary>
        public Brand Brand { get; set; }

        ///// <summary>
        /////  描述属性
        ///// </summary>
        //public List<ProductTypePropertyBasic> ProductTypePropertyBasics { get; set; }

        public List<ProductProperty> ProductPropertys { get; set; }

        public List<ProductPropertyValue> ProductPropertyValues { get; set; }

        /// <summary>
        /// 所属分组
        /// </summary>
        public List<CustomerCategory> CustomerCategorys { get; set; }



        public ProductShowDomain()
        {
            this.CustomerCategorys = new List<CustomerCategory>();
            this.ProductPropertys = new List<ProductProperty>();
            this.ProductPropertyValues = new List<ProductPropertyValue>();
        }
    }
}
